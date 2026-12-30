using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;
using Arietta;
using Arietta.Core;
using Arietta.Features.GamePacks;
using Arietta.Features.ViewHost;
using Arietta.Localization;
using Arietta.PluginApi;
using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Windows.Foundation;
using Windows.Storage;
using Windows.Storage.Pickers;
using Windows.UI;

namespace SilverPalace.Plugin.GachaUi;

public sealed class GachaPage : Page, IPluginPageInitialize
{
    private const string PackId = GachaStore.PackId;
    private const string ViewResource = "SilverPalace.Plugin.GachaUi.GachaView.xaml";
    private const string HiddenPoolsKey = "gacha-hidden-pools";

    private const double EntranceDelayMs = 45;

    private static readonly Color Green = Color.FromArgb(0xFF, 0x00, 0xE0, 0x79);
    private static readonly Color Red = Color.FromArgb(0xFF, 0xC8, 0x3C, 0x23);
    private static readonly Color Transparent = Color.FromArgb(0x00, 0x00, 0x00, 0x00);
    private static readonly SolidColorBrush Item5Brush = new(Color.FromArgb(0xFF, 0xFF, 0xD7, 0x51));
    private static readonly SolidColorBrush Item4Brush = new(Color.FromArgb(0xFF, 0xA9, 0x7E, 0xE3));

    private readonly GachaPageVm _vm = new();
    private ScrollViewer? _columnsScroll;
    private ListView? _poolsList;
    private ComboBox? _gachaLangCombo;
    private bool _ready;
    private bool _suppressSelection;
    private CancellationTokenSource? _loadCts;
    private string _lang = "zh-Hans";
    private string _server = "CN";
    private string _uid = "";

    private static readonly string[] UiLangCodes =
        ["zh-Hans", "zh-Hant", "en", "ja", "ko", "fr", "de", "es", "th", "pt-BR"];

    public GachaPage()
    {
        try { Assembly.Load("CommunityToolkit.WinUI.Controls.Segmented"); } catch { }
        string xaml = ReadEmbeddedView();
        FrameworkElement root;
        try { root = (FrameworkElement)XamlReader.Load(xaml); }
        catch (Exception) { root = (FrameworkElement)XamlReader.Load(FallbackSegmented(xaml)); }

        _vm.RefreshCommand = new Relay(p => _ = LoadAsync(p as string == "cache" ? "cache" : "incremental"));
        _vm.CopyUrlCommand = new Relay(_ => Toast("informational", PackLang.Text(_lang, "gacha.sync.paste.help")));

        _vm.OnSelectedAccountChanged = opt =>
        {
            if (!_ready || _suppressSelection || opt is null) return;
            PackDataStore.SetText(PackId, PackDataStore.CommunityCredentialName, opt.Uid);
            Render();
        };

        root.Opacity = 0;
        Content = root;

        PackNavigationEntrance.ClipToBounds(this);
        var entranceTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(EntranceDelayMs) };
        entranceTimer.Tick += (_, _) =>
        {
            entranceTimer.Stop();
            root.Opacity = 1;
            PackNavigationEntrance.PlaySlideUp(root);
        };
        entranceTimer.Start();
        root.DataContext = _vm;

        _columnsScroll = root.FindName("ScrollViewer_Columns") as ScrollViewer;
        _poolsList = root.FindName("ListView_GachaPools") as ListView;
        _gachaLangCombo = root.FindName("ComboBox_GachaLanguage") as ComboBox;

        if (_gachaLangCombo is not null)
        {
            _gachaLangCombo.DataContext = _vm;
            foreach (ComboBoxItem item in _gachaLangCombo.Items.OfType<ComboBoxItem>())
                item.DataContext = _vm;
        }

        if (root.FindName("MenuFlyoutItem_ViaCloudGame") is MenuFlyoutItem cloud) cloud.Visibility = Visibility.Collapsed;
        if (_columnsScroll is not null) _columnsScroll.SizeChanged += (_, _) => UpdatePoolColumnWidth();
        if (root.FindName("ImportUrl_Click") is MenuFlyoutItem importUrl) importUrl.Click += (_, _) => _ = PasteUrlAsync();
        if (root.FindName("ClearSavedUrl_Click") is Button clearCache) clearCache.Click += (_, _) => ClearCache();
        if (root.FindName("ExportUgf_Click") is MenuFlyoutItem exportUgf) exportUgf.Click += (_, _) => _ = ExportAsync();
        if (root.FindName("ExportExcel_Click") is MenuFlyoutItem exportExcel) exportExcel.Click += (_, _) => _ = ExportAsync();
        if (root.FindName("ExportCsv_Click") is MenuFlyoutItem exportCsv) exportCsv.Click += (_, _) => _ = ExportAsync();
        if (root.FindName("Button_Import") is Button importBtn) importBtn.Click += (_, _) => _ = ImportAsync();
        if (root.FindName("DeletePlayer_Click") is Button deleteBtn) deleteBtn.Click += (_, _) => DeletePlayer();
        if (root.FindName("ToggleItemStatsPane_Click") is Button statsBtn) statsBtn.Click += (_, _) => _vm.IsPaneOpen = !_vm.IsPaneOpen;
        if (_gachaLangCombo is not null) _gachaLangCombo.SelectionChanged += (_, _) => OnGachaLangChanged();
        if (_poolsList is not null) _poolsList.SelectionChanged += (_, _) => OnHidePoolsChanged();
        Unloaded += (_, _) => _loadCts?.Cancel();
    }

    public Task InitializeAsync()
    {
        _ready = true;
        _server = MainView.CurrentGameEntry?.Pack?.ServerCode ?? "CN";
        _lang = GamePack.LanguageTagFor(UiLanguage.Current);
        ApplyChrome();
        return LoadAsync("cache");
    }

    private void ApplyChrome()
    {
        _vm.Strings = new SpStrings();
        _suppressSelection = true;
        int idx = Array.IndexOf(UiLangCodes, _lang);
        if (_gachaLangCombo is not null)
            _gachaLangCombo.SelectedIndex = idx >= 0 ? idx : 0;
        _suppressSelection = false;
    }

    private void OnGachaLangChanged()
    {
        if (!_ready || _suppressSelection || _gachaLangCombo is null) return;
        int i = _gachaLangCombo.SelectedIndex;
        if (i < 0 || i >= UiLangCodes.Length || UiLangCodes[i] == _lang) return;
        _lang = UiLangCodes[i];
        Render();
    }

    private void OnHidePoolsChanged()
    {
        if (!_ready || _suppressSelection || _poolsList is null) return;
        var visibleIds = _poolsList.SelectedItems.OfType<PoolItem>().Select(p => p.PoolId).ToHashSet(StringComparer.Ordinal);
        var all = GachaData.PoolOrder.Select(id => id.ToString(CultureInfo.InvariantCulture)).ToList();
        var hidden = all.Where(id => !visibleIds.Contains(id)).ToHashSet(StringComparer.Ordinal);
        WriteHiddenPools(hidden);
        Render();
    }

    private async Task LoadAsync(string mode, string? pasteUrl = null)
    {
        if (!_ready || _vm.IsLoading) return;
        _vm.IsLoading = true;
        _loadCts?.Cancel();
        var cts = new CancellationTokenSource();
        _loadCts = cts;
        try
        {
            var req = new JsonObject
            {
                ["mode"] = mode,
                ["server"] = _server,
                ["lang"] = _lang,
                ["ui_lang"] = _lang,
                ["credential"] = ReadCredential(),
                ["data_dir"] = Path.Combine(AppConfig.LocalFolder, "gamepacks", PackId),
            };
            if (pasteUrl is not null)
            {
                req["u8_token"] = pasteUrl;
                req["provider"] = "silverpalace-paste";
            }
            string raw = await CSharpProvider.InvokeAsync("gacha-model", req.ToJsonString(), cts.Token)
                .ConfigureAwait(true);
            if (cts.IsCancellationRequested) return;
            JsonObject? envelope = JsonNode.Parse(raw) as JsonObject;
            if (envelope?["ok"]?.GetValue<bool>() != true)
                Toast("error", envelope?["error"]?["message"]?.GetValue<string>() ?? "同步失败");
            else if (envelope["toast"] is JsonObject toast)
                Toast(toast["severity"]?.GetValue<string>() ?? "informational", toast["message"]?.GetValue<string>());
            Render();
        }
        catch (OperationCanceledException) { }
        catch (Exception ex)
        {
            Toast("error", $"{ex.GetType().Name}: {ex.Message}");
            Render();
        }
        finally
        {
            if (ReferenceEquals(_loadCts, cts)) _loadCts = null;
            cts.Dispose();
            _vm.IsLoading = false;
        }
    }

    private static string ReadCredential()
        => PackDataStore.GetText(PackId, PackDataStore.CommunityCredentialName) ?? "";

    private static void Toast(string severity, string? message)
    {
        if (!string.IsNullOrEmpty(message) && PluginHostServices.Toast is { } toast)
            toast.Show(severity, null, message);
    }

    private void ClearCache()
    {
        if (_uid.Length > 0) GachaStore.Delete(_uid);
        Toast("success", PackLang.Text(_lang, "provider.ok.gachaCacheCleared"));
        Render();
    }

    private void DeletePlayer()
    {
        if (_uid.Length == 0) return;
        GachaStore.Delete(_uid);
        PackDataStore.SetText(PackId, PackDataStore.CommunityCredentialName, null);
        _uid = "";
        Render();
    }

    private static readonly Dictionary<string, ImageSource?> IconCache = new(StringComparer.Ordinal);

    private static ImageSource? LoadIcon(string canonicalName)
    {
        string? id = GachaCatalog.IconId(canonicalName);
        string prefix = "icon_character_head_";
        if (id is null)
        {
            id = GachaCatalog.WeaponIconId(canonicalName);
            prefix = "icon_weapon_";
        }
        if (id is null) return null;
        string cacheKey = prefix + id;
        if (IconCache.TryGetValue(cacheKey, out ImageSource? cached)) return cached;

        ImageSource? source = null;
        string folder = MainView.CurrentGameEntry?.Pack?.Folder ?? "";
        if (folder.Length > 0)
        {
            string file = Path.Combine(folder, "assets", "gacha", "icons", $"{cacheKey}.webp");
            if (File.Exists(file))
            {
                try
                {

                    source = new BitmapImage(new Uri(file)) { DecodePixelWidth = 160 };
                }
                catch { source = null; }
            }
        }
        IconCache[cacheKey] = source;
        return source;
    }

    private void Render()
    {
        var accounts = GachaStore.Accounts();
        string credential = ReadCredential();
        _uid = GachaStore.UidFromCredential(credential) ?? accounts.FirstOrDefault().Uid ?? "";

        var records = _uid.Length > 0 ? GachaStore.Load(_uid) : [];
        var summary = GachaData.Summarise(records);
        string canonical = GachaCatalog.Canonical(_lang);
        var hidden = ReadHiddenPools();

        _vm.Pools = summary.Pools
            .Where(p => !hidden.Contains(p.PoolId))
            .Select(p => BuildPool(p, canonical)).ToList();

        var itemIndex = new Dictionary<string, (int Count, int Quality)>(StringComparer.Ordinal);
        foreach (var r in records)
        {
            if (r.Rarity is not (4 or 5) || r.Name.Length == 0) continue;
            itemIndex.TryGetValue(r.Name, out var old);
            itemIndex[r.Name] = (old.Count + 1, Math.Max(old.Quality, r.Rarity));
        }
        _vm.ItemStats = itemIndex
            .OrderByDescending(kv => kv.Value.Quality)
            .ThenByDescending(kv => kv.Value.Count)
            .Select(kv => new SpItemStatVm
            {
                Name = GachaCatalog.Translate(kv.Key, canonical),
                CountText = "×" + kv.Value.Count.ToString(CultureInfo.InvariantCulture),
                QualityBrush = kv.Value.Quality >= 5 ? Item5Brush : Item4Brush,
                Icon = LoadIcon(kv.Key),
            }).ToList();

        _vm.HasData = records.Count > 0;
        _vm.HasItemStats = _vm.ItemStats.Count > 0;

        _suppressSelection = true;
        _vm.Accounts = accounts.Select(a => new AccountOption(a.Uid, a.Uid)).ToList();
        _vm.SelectedAccount = _vm.Accounts.FirstOrDefault(a => a.Uid == _uid) ?? _vm.Accounts.FirstOrDefault();
        if (_poolsList is not null)
        {
            _poolsList.ItemsSource = GachaData.PoolOrder
                .Select(id => new PoolItem(id.ToString(CultureInfo.InvariantCulture), PoolDisplayName(id))).ToList();
            _poolsList.SelectedItems.Clear();
            foreach (PoolItem item in _poolsList.Items)
                if (!hidden.Contains(item.PoolId)) _poolsList.SelectedItems.Add(item);
        }
        _suppressSelection = false;

        UpdatePoolColumnWidth();
    }

    private static string PoolDisplayName(int id)
    {
        string name = PackLang.Text("zh-Hans", "gacha.pool." + id);
        return name.StartsWith("gacha.pool.", StringComparison.Ordinal) ? GachaData.PoolName(id) : name;
    }

    private SpPoolVm BuildPool(GachaData.PoolStats stat, string canonical)
    {
        string poolName = PackLang.Text(_lang, "gacha.pool." + stat.PoolId);
        if (poolName.StartsWith("gacha.pool.", StringComparison.Ordinal)) poolName = stat.PoolName;

        int guarantee = stat.HardPity > 0 ? stat.HardPity : 80;
        int point = Math.Max(1, (int)(guarantee * 0.8));
        string range = stat.FirstTime is null ? "" :
            $"{CstDate(stat.FirstTime.Value)} - {CstDate(stat.LastTime!.Value)}";
        int threeStars = Math.Max(0, stat.Pulls - stat.FiveStars - stat.FourStars);

        var items5 = new List<SpBarVm>
        {
            new()
            {
                Name = Lang.Instance.GachaLog_PityBuilt,
                Pity = stat.CurrentPity.ToString(CultureInfo.InvariantCulture),
                Time = PityText(stat),
                BarBrush = CreateBarBrush(stat.CurrentPity, point, guarantee),
            },
        };
        foreach (var e in stat.Events)
        {
            items5.Add(new SpBarVm
            {
                Name = GachaCatalog.Translate(e.Name, canonical),
                Pity = e.FivePity.ToString(CultureInfo.InvariantCulture),
                Time = e.Time,
                BarBrush = CreateBarBrush(e.FivePity, point, guarantee),
                Icon = LoadIcon(e.Name),
                UpColumnVisibility = stat.HasUp ? Visibility.Visible : Visibility.Collapsed,
                UpTextOpacity = e.IsUp ? 1 : 0,
            });
        }

        var items4 = new List<SpBarVm>();
        foreach (var e in stat.FourEvents.AsEnumerable().Reverse().Take(60))
        {
            items4.Add(new SpBarVm
            {
                Name = GachaCatalog.Translate(e.Name, canonical),
                Pity = e.Pity.ToString(CultureInfo.InvariantCulture),
                Time = e.Time,
                BarBrush = CreateBarBrush(e.Pity, point, guarantee),
                Icon = LoadIcon(e.Name),
            });
        }

        return new SpPoolVm
        {
            Name = poolName,
            Total = stat.Pulls.ToString(CultureInfo.InvariantCulture),
            Range = range,
            Avg5Text = stat.AverageFiveStars?.ToString("0.00", CultureInfo.InvariantCulture) ?? "--",
            UpText = stat.AverageUpFiveStars.HasValue
                ? $"{stat.AverageUpFiveStars.Value.ToString("0.00", CultureInfo.InvariantCulture)} ({stat.UpFiveStars})" : "",
            UpLabelVisibility = stat.HasUp ? Visibility.Visible : Visibility.Collapsed,
            Count5Text = $"{stat.FiveStars} [{Pct(stat.FiveStars, stat.Pulls)}%]",
            Count4Text = $"{stat.FourStars} [{Pct(stat.FourStars, stat.Pulls)}%]",
            Count3Text = $"{threeStars} [{Pct(threeStars, stat.Pulls)}%]",
            Items5 = items5,
            Items4 = items4,
        };
    }

    private static Brush CreateBarBrush(int pity, int point, int guarantee)
    {
        double offset = Math.Clamp((double)pity / guarantee, 0, 1);
        Color color = pity < point ? Green : Red;
        var brush = new LinearGradientBrush
        {
            StartPoint = new Point(0, 0), EndPoint = new Point(1, 0), Opacity = 0.4,
        };
        brush.GradientStops.Add(new GradientStop { Color = color, Offset = 0 });
        brush.GradientStops.Add(new GradientStop { Color = color, Offset = offset });
        brush.GradientStops.Add(new GradientStop { Color = Transparent, Offset = offset });
        return brush;
    }

    private static string Pct(int count, int total)
        => total > 0 ? (100.0 * count / total).ToString("0.00", CultureInfo.InvariantCulture) : "0.00";

    private static string CstDate(double unix)
        => DateTimeOffset.FromUnixTimeSeconds((long)unix).ToOffset(TimeSpan.FromHours(8))
            .ToString("yyyy/MM/dd HH:mm:ss", CultureInfo.InvariantCulture);

    private string PityText(GachaData.PoolStats stat) => stat.Status switch
    {
        "invalid" => PackLang.Text(_lang, "gacha.pity.invalid"),
        "lower_bound" => PackLang.Text(_lang, "gacha.pity.lowerBound", stat.CurrentPity),
        "debut_limit" => PackLang.Text(_lang, "gacha.pity.debutLimit", stat.CurrentPity),
        "empty" => "0",
        _ => stat.CurrentPity.ToString(CultureInfo.InvariantCulture),
    };

    private static HashSet<string> ReadHiddenPools()
    {
        string raw = PackDataStore.GetText(PackId, HiddenPoolsKey) ?? "";
        return new HashSet<string>(raw.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries),
            StringComparer.Ordinal);
    }

    private static void WriteHiddenPools(HashSet<string> set)
        => PackDataStore.SetText(PackId, HiddenPoolsKey, string.Join(',', set));

    private void UpdatePoolColumnWidth()
    {
        if (_columnsScroll is null || _vm.Pools.Count == 0) return;
        double viewport = _columnsScroll.ViewportWidth > 0 ? _columnsScroll.ViewportWidth : _columnsScroll.ActualWidth;
        if (viewport <= 0) return;
        const int visibleColumns = 4;
        const double sideMargin = 48, gap = 12, peek = 20;
        double peekReserve = _vm.Pools.Count > visibleColumns ? peek : 0;
        double width = Math.Clamp(Math.Floor(
            (viewport - sideMargin - gap * (visibleColumns - 1) - peekReserve) / visibleColumns), 240, 360);
        foreach (var pool in _vm.Pools) pool.ColumnWidth = width;
    }

    private async Task PasteUrlAsync()
    {
        var box = new TextBox { PlaceholderText = "https://...", AcceptsReturn = false, Margin = new Thickness(0, 8, 0, 0) };
        var dialog = new ContentDialog
        {
            XamlRoot = XamlRoot,
            Title = PackLang.Text(_lang, "gacha.sync.paste.label"),
            Content = new StackPanel
            {
                Children =
                {
                    new TextBlock
                    {
                        Text = PackLang.Text(_lang, _server.Equals("GL", StringComparison.OrdinalIgnoreCase)
                            ? "gacha.sync.paste.help.gl" : "gacha.sync.paste.help"),
                        TextWrapping = TextWrapping.Wrap, FontSize = 13,
                    },
                    box,
                },
            },
            PrimaryButtonText = "确定", CloseButtonText = "取消",
        };
        if (await dialog.ShowAsync() != ContentDialogResult.Primary) return;
        string url = box.Text?.Trim() ?? "";
        if (url.Length > 0) await LoadAsync("incremental", url).ConfigureAwait(true);
    }

    private async Task ImportAsync()
    {
        var picker = new FileOpenPicker();
        WinRT.Interop.InitializeWithWindow.Initialize(picker,
            WinRT.Interop.WindowNative.GetWindowHandle(MainWindow.Current));
        picker.FileTypeFilter.Add(".json");
        Windows.Storage.StorageFile? file = await picker.PickSingleFileAsync();
        if (file is null) return;
        string text = await FileIO.ReadTextAsync(file);
        var req = new JsonObject
        {
            ["mode"] = "cache", ["server"] = _server, ["lang"] = _lang, ["ui_lang"] = _lang,
            ["credential"] = ReadCredential(), ["ugf"] = text,
        };
        string raw = await CSharpProvider.InvokeAsync("gacha-import", req.ToJsonString(), CancellationToken.None)
            .ConfigureAwait(true);
        JsonObject? envelope = JsonNode.Parse(raw) as JsonObject;
        if (envelope?["ok"]?.GetValue<bool>() != true)
            Toast("error", envelope?["error"]?["message"]?.GetValue<string>());
        else Toast("success", envelope["result"]?["message"]?.GetValue<string>());
        Render();
    }

    private async Task ExportAsync()
    {
        string raw = await CSharpProvider.InvokeAsync("gacha-export", new JsonObject
        {
            ["mode"] = "cache", ["server"] = _server, ["lang"] = _lang, ["ui_lang"] = _lang,
            ["credential"] = ReadCredential(),
        }.ToJsonString(), CancellationToken.None).ConfigureAwait(true);
        JsonObject? envelope = JsonNode.Parse(raw) as JsonObject;
        if (envelope?["ok"]?.GetValue<bool>() != true)
        {
            Toast("error", envelope?["error"]?["message"]?.GetValue<string>());
            return;
        }
        string ugf = envelope["result"]?["ugf"]?.GetValue<string>() ?? "";
        if (ugf.Length == 0) return;
        var picker = new FileSavePicker();
        WinRT.Interop.InitializeWithWindow.Initialize(picker,
            WinRT.Interop.WindowNative.GetWindowHandle(MainWindow.Current));
        picker.SuggestedStartLocation = PickerLocationId.DocumentsLibrary;
        picker.FileTypeChoices.Add("UGF JSON", new List<string> { ".json" });
        picker.SuggestedFileName = $"silver-palace-gacha-{_uid}";
        Windows.Storage.StorageFile? file = await picker.PickSaveFileAsync();
        if (file is not null) await FileIO.WriteTextAsync(file, ugf);
    }

    private static string ReadEmbeddedView()
    {
        using Stream? stream = typeof(GachaPage).Assembly.GetManifestResourceStream(ViewResource);
        if (stream is null) throw new InvalidOperationException($"Missing embedded view: {ViewResource}");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    private static string FallbackSegmented(string xaml)
    {
        const string replacement =
            "<Grid Margin=\"0,10,0,6\" HorizontalAlignment=\"Stretch\" " +
            "BorderBrush=\"{StaticResource GachaColumnDivider}\" BorderThickness=\"1\" CornerRadius=\"4\">" +
            "<Grid.ColumnDefinitions><ColumnDefinition Width=\"*\" /><ColumnDefinition Width=\"*\" /></Grid.ColumnDefinitions>" +
            "<Button Grid.Column=\"0\" Padding=\"0\" BorderThickness=\"0\" CornerRadius=\"3,0,0,3\" " +
            "Background=\"{Binding Tab5Background}\" Command=\"{Binding Select5Command}\">" +
            "<Grid><TextBlock FontSize=\"15\" FontWeight=\"SemiBold\" Foreground=\"{StaticResource GachaStar5}\" Text=\"5★\" />" +
            "<Border Height=\"2\" VerticalAlignment=\"Bottom\" Background=\"{StaticResource GachaStar5}\" Visibility=\"{Binding Ind5Visibility}\" /></Grid></Button>" +
            "<Button Grid.Column=\"1\" Padding=\"0\" BorderThickness=\"0\" CornerRadius=\"0,3,3,0\" " +
            "Background=\"{Binding Tab4Background}\" Command=\"{Binding Select4Command}\">" +
            "<Grid><TextBlock FontSize=\"15\" FontWeight=\"SemiBold\" Foreground=\"{StaticResource GachaStar4}\" Text=\"4★\" />" +
            "<Border Height=\"2\" VerticalAlignment=\"Bottom\" Background=\"{StaticResource GachaStar4}\" Visibility=\"{Binding Ind4Visibility}\" /></Grid></Button>" +
            "</Grid>";
        return Regex.Replace(xaml, @"<cwc:Segmented[\s\S]*?</cwc:Segmented>", replacement);
    }

    private sealed record AccountOption(string Uid, string Display);
    private sealed record PoolItem(string PoolId, string Name);

    private sealed class SpStrings
    {
        private readonly Lang _host = Lang.Instance;
        public string GachaLangOption_De => _host.GachaLangOption_De;
        public string GachaLangOption_En => _host.GachaLangOption_En;
        public string GachaLangOption_Es => _host.GachaLangOption_Es;
        public string GachaLangOption_Fr => _host.GachaLangOption_Fr;
        public string GachaLangOption_Ja => _host.GachaLangOption_Ja;
        public string GachaLangOption_Ko => _host.GachaLangOption_Ko;
        public string GachaLangOption_PtBr => _host.GachaLangOption_PtBr;
        public string GachaLangOption_Th => _host.GachaLangOption_Th;
        public string GachaLangOption_ZhHans => _host.GachaLangOption_ZhHans;
        public string GachaLangOption_ZhHant => _host.GachaLangOption_ZhHant;
        public string GachaLogPage_Avg5 => _host.GachaLogPage_Avg5;
        public string GachaLogPage_ClearSavedUrl => _host.GachaLogPage_ClearSavedUrl;
        public string GachaLogPage_ConveneRecords => _host.GachaLogPage_ConveneRecords;
        public string GachaLogPage_CopyUrl => _host.GachaLogPage_CopyUrl;
        public string GachaLogPage_DeletePlayer => _host.GachaLogPage_DeletePlayer;
        public string GachaLogPage_EmptyDesc => _host.GachaLogPage_EmptyDesc;
        public string GachaLogPage_EmptyTitle => _host.GachaLogPage_EmptyTitle;
        public string GachaLogPage_ExportAs => _host.GachaLogPage_ExportAs;
        public string GachaLogPage_ExportFormatCsv => _host.GachaLogPage_ExportFormatCsv;
        public string GachaLogPage_ExportFormatExcel => _host.GachaLogPage_ExportFormatExcel;
        public string GachaLogPage_ExportFormatUgf => _host.GachaLogPage_ExportFormatUgf;
        public string GachaLogPage_HidePools => _host.GachaLogPage_HidePools;
        public string GachaLogPage_ImportExport => _host.GachaLogPage_ImportExport;
        public string GachaLogPage_ImportRecords => _host.GachaLogPage_ImportRecords;
        public string GachaLogPage_InputUrl => _host.GachaLogPage_InputUrl;
        public string GachaLogPage_ItemStats => _host.GachaLogPage_ItemStats;
        public string GachaLogPage_Language => _host.GachaLogPage_Language;
        public string GachaLogPage_LinkHelp => _host.GachaLogPage_LinkHelp;
        public string GachaLogPage_LinkHelpDesc => _host.GachaLogPage_LinkHelpDesc;
        public string GachaLogPage_OtherSettings => _host.GachaLogPage_OtherSettings;
        public string GachaLogPage_Refresh => _host.GachaLogPage_Refresh;
        public string GachaLogPage_SelectPlayer => _host.GachaLogPage_SelectPlayer;
        public string GachaLogPage_Stat => _host.GachaLogPage_Stat;
        public string GachaLogPage_Up => _host.GachaLogPage_Up;
        public string GachaLogPage_UpdateAll => _host.GachaLogPage_UpdateAll;
        public string GachaLogPage_UpdateSavedUrl => _host.GachaLogPage_UpdateSavedUrl;
        public string GachaLogPage_ViaCloudGame => _host.GachaLogPage_ViaCloudGame;
        public string SettingPage_AppSettings => _host.SettingPage_AppSettings;
    }

    private sealed class Relay : ICommand
    {
        private readonly Action<object?> _run;
        public Relay(Action<object?> run) => _run = run;
        public bool CanExecute(object? parameter) => true;
        public void Execute(object? parameter) => _run(parameter);
        public event EventHandler? CanExecuteChanged;
    }

    private sealed class GachaPageVm : INotifyPropertyChanged
    {
        private List<SpPoolVm> _pools = [];
        private List<SpItemStatVm> _itemStats = [];
        private List<AccountOption> _accounts = [];
        private AccountOption? _selectedAccount;
        private SpStrings _strings = new();
        private bool _hasData, _hasItemStats, _isPaneOpen, _isLoading;
        public ICommand RefreshCommand { get; set; } = new Relay(_ => { });
        public ICommand CopyUrlCommand { get; set; } = new Relay(_ => { });
        public List<SpPoolVm> Pools { get => _pools; set { _pools = value; On(); } }
        public List<SpItemStatVm> ItemStats { get => _itemStats; set { _itemStats = value; On(); } }
        public List<AccountOption> Accounts { get => _accounts; set { _accounts = value; On(); } }
        public Action<AccountOption?>? OnSelectedAccountChanged { get; set; }
        public AccountOption? SelectedAccount
        {
            get => _selectedAccount;
            set
            {
                if (ReferenceEquals(_selectedAccount, value)) return;
                _selectedAccount = value;
                On();
                OnSelectedAccountChanged?.Invoke(value);
            }
        }
        public SpStrings Strings { get => _strings; set { _strings = value; On(); } }
        public bool HasData { get => _hasData; set { _hasData = value; On(); On(nameof(ContentVisibility)); On(nameof(EmptyVisibility)); } }
        public bool HasItemStats { get => _hasItemStats; set { _hasItemStats = value; On(); } }
        public bool IsPaneOpen { get => _isPaneOpen; set { _isPaneOpen = value; On(); } }
        public bool IsLoading { get => _isLoading; set { _isLoading = value; On(); On(nameof(IsNotLoading)); On(nameof(LoadingVisibility)); } }
        public bool IsNotLoading => !_isLoading;
        public Visibility LoadingVisibility => _isLoading ? Visibility.Visible : Visibility.Collapsed;
        public Visibility ContentVisibility => _hasData ? Visibility.Visible : Visibility.Collapsed;
        public Visibility EmptyVisibility => _hasData ? Visibility.Collapsed : Visibility.Visible;
        public event PropertyChangedEventHandler? PropertyChanged;
        private void On([CallerMemberName] string? name = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    private sealed class SpPoolVm : INotifyPropertyChanged
    {
        private static readonly SolidColorBrush SelectedTabBrush = new(Color.FromArgb(0x1A, 0xFF, 0xFF, 0xFF));
        private static readonly SolidColorBrush IdleTabBrush = new(Colors.Transparent);

        private double _columnWidth = 268;
        private int _selectedRarityIndex;
        public SpPoolVm()
        {
            Select5Command = new Relay(_ => SelectedRarityIndex = 0);
            Select4Command = new Relay(_ => SelectedRarityIndex = 1);
        }
        public string Name { get; init; } = "";
        public string Total { get; init; } = "";
        public string Range { get; init; } = "";
        public string Avg5Text { get; init; } = "";
        public string UpText { get; init; } = "";
        public Visibility UpLabelVisibility { get; init; } = Visibility.Collapsed;
        public string Count5Text { get; init; } = "";
        public string Count4Text { get; init; } = "";
        public string Count3Text { get; init; } = "";
        public List<SpBarVm> Items5 { get; init; } = [];
        public List<SpBarVm> Items4 { get; init; } = [];
        public ICommand Select5Command { get; }
        public ICommand Select4Command { get; }
        public double ColumnWidth { get => _columnWidth; set { if (_columnWidth == value) return; _columnWidth = value; On(); } }
        public int SelectedRarityIndex
        {
            get => _selectedRarityIndex;
            set
            {
                if (_selectedRarityIndex == value) return;
                _selectedRarityIndex = value;
                On(); On(nameof(Is5Selected)); On(nameof(Is4Selected));
                On(nameof(Tab5Background)); On(nameof(Tab4Background));
                On(nameof(Ind5Visibility)); On(nameof(Ind4Visibility));
            }
        }
        public Visibility Is5Selected => _selectedRarityIndex == 0 ? Visibility.Visible : Visibility.Collapsed;
        public Visibility Is4Selected => _selectedRarityIndex == 1 ? Visibility.Visible : Visibility.Collapsed;
        public Brush Tab5Background => _selectedRarityIndex == 0 ? SelectedTabBrush : IdleTabBrush;
        public Brush Tab4Background => _selectedRarityIndex == 1 ? SelectedTabBrush : IdleTabBrush;
        public Visibility Ind5Visibility => _selectedRarityIndex == 0 ? Visibility.Visible : Visibility.Collapsed;
        public Visibility Ind4Visibility => _selectedRarityIndex == 1 ? Visibility.Visible : Visibility.Collapsed;
        public event PropertyChangedEventHandler? PropertyChanged;
        private void On([CallerMemberName] string? name = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    private sealed class SpBarVm
    {
        public string Name { get; init; } = "";
        public string Pity { get; init; } = "";
        public string Time { get; init; } = "";
        public Brush BarBrush { get; init; } = new SolidColorBrush(Transparent);
        public ImageSource? Icon { get; init; }
        public Visibility IconVisibility => Icon is null ? Visibility.Collapsed : Visibility.Visible;
        public Visibility UpColumnVisibility { get; init; } = Visibility.Collapsed;
        public double UpTextOpacity { get; init; }
    }

    private sealed class SpItemStatVm
    {
        public string Name { get; init; } = "";
        public string CountText { get; init; } = "";
        public Brush QualityBrush { get; init; } = Item4Brush;
        public ImageSource? Icon { get; init; }
        public Visibility IconVisibility => Icon is null ? Visibility.Collapsed : Visibility.Visible;
        public Visibility NameVisibility => Icon is null ? Visibility.Visible : Visibility.Collapsed;
    }
}
