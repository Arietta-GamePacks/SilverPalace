using System;
using System.Collections.Generic;

namespace SilverPalace.Plugin;

public static partial class PackLang
{

    private static readonly LangEntry Th = new(
        "th",
        Strings: new(StringComparer.Ordinal)
        {
            ["pack.name"] = "Silver Palace",
            ["pack.intro"] = "Silver Palace คือเกม RPG แอ็กชันแนวสืบสวนในเมือง lớn คุณจะสืบความจริงเบื้องหลังกระสุนนัดนั้นในซิลเวอร์เนีย โดยเลือกเส้นทางระหว่างการทูต การไขปริศนา สัญชาตญาณ และเหล็กกล้า — ซึ่งกำหนดไม่เพียงชะตาของคุณ แต่รวมถึงของคนอีกมาก",
            ["pack.developer"] = "Elementa Games",
            ["pack.server.global"] = "โกลบอล",
            ["pack.server.cn"] = "จีน",

            ["provider.error.noGameDir"] = "ยังไม่ได้ตั้งค่าเส้นทางเกม โปรดระบุตำแหน่งเกมในการตั้งค่า",
            ["provider.error.exeMissing"] = "ไม่พบไฟล์เกม โปรดตรวจสอบว่าติดตั้งเกมถูกต้อง",
            ["provider.error.memName"] = "สร้างหน่วยความจำร่วมสำหรับเริ่มเกมไม่สำเร็จ",
            ["provider.error.payload"] = "ข้อมูลเริ่มเกมใหญ่เกินไปสำหรับหน่วยความจำร่วม",
            ["provider.error.launchFailed"] = "เริ่มเกมไม่สำเร็จ",
            ["provider.error.accountNotFound"] = "ไม่พบบัญชี อาจถูกลบแล้ว",
            ["provider.error.gameRunning"] = "เกมกำลังทำงาน กรุณาปิดก่อนสลับบัญชี",
            ["provider.error.noActiveAccount"] = "ไม่พบสถานะการเข้าสู่ระบบเกม กรุณาเข้าสู่ระบบเกมก่อน",
            ["provider.error.badSnapshot"] = "ข้อมูลสำรองบัญชีเสียหายหรือไม่ครบ กรุณาบันทึกบัญชีปัจจุบันอีกครั้ง",
            ["provider.error.cacheChanging"] = "ไฟล์เกมเปลี่ยนแปลงระหว่างบันทึกบัญชี โปรดออกจากเกมแล้วลองใหม่",
            ["gacha.pool.2001"] = "ละครจำกัด",
            ["gacha.pool.1001"] = "ละครปกติ",
            ["gacha.pool.3001"] = "บทสนทนาจำกัด",
            ["gacha.pool.1002"] = "บทสนทนาปกติ",
            ["gacha.pool.4001"] = "ละครเปิดตัว",
            ["gacha.label.pity"] = "Pity ปัจจุบัน",
            ["gacha.label.avgFive"] = "เฉลี่ย 5★",
            ["gacha.label.five"] = "5★",
            ["gacha.label.four"] = "4★",
            ["gacha.label.upFive"] = "UP จำกัด",
            ["gacha.label.up"] = "UP",
            ["gacha.label.offUp"] = "ปกติ",
            ["gacha.label.count"] = "×{n}",
            ["gacha.pity.invalid"] = "ข้อมูลผิดปกติ",
            ["gacha.pity.lowerBound"] = "≥{0} (ขาดข้อมูลก่อนหน้า)",
            ["gacha.pity.debutLimit"] = "{0} (ถึงขีดจำกัด)",
            ["gacha.sync.hint"] = "กด \"อัปเดต\" เพื่อซิงก์จากเซสชันในเครื่องโดยอัตโนมัติ หรือวางลิงก์ / นำเข้า JSON",
            ["gacha.sync.hint.gl"] = "เซิร์ฟเวอร์โลกอ่านเซสชันในเครื่องอัตโนมัติไม่ได้ ให้เปิดบันทึกในเกม คัดลอกลิงก์ แล้วกด \"วางลิงก์บันทึกการสุ่ม\" (1 ลิงก์ต่อ 1 พูล) หรือนำเข้า UGF JSON แทน",
            ["gacha.sync.paste.help.gl"] = "ticket ของเซิร์ฟเวอร์โลกใช้ได้ครั้งเดียวและหมดอายุใน ~90 วิ ให้บล็อกโดเมนด้วย proxy → เปิดบันทึกในเกม → คัดลอกลิงก์ https เต็มจากหน้า error ของเบราว์เซอร์ → วางที่นี่ (1 ลิงก์ต่อ 1 พูล)",
            ["gacha.sync.glGuide"] = "ไม่พบลิงก์ กรุณาเปิด [บันทึกการสุ่ม] ในเกมอีกครั้ง",
            ["gacha.sync.paste.label"] = "วางลิงก์บันทึกการสุ่ม",
            ["gacha.sync.paste.help"] = "เซิร์ฟเวอร์ CN กด \"อัปเดต\" ได้เลย สำหรับนำเข้าด้วยตนเองให้คัดลอกลิงก์เมื่อเปิดบันทึกในเกม แล้ววางที่นี่",
            ["provider.error.gachaExportEmpty"] = "ยังไม่มีบันทึกส่งออก",
            ["provider.error.gachaUidMismatch"] = "UID ที่นำเข้า ({0}) ไม่ตรงกับบัญชีปัจจุบัน ({1})",
            ["provider.ok.gachaImport"] = "นำเข้าบันทึกใหม่ {0} รายการ (รวม {1})",
            ["provider.ok.gachaCacheCleared"] = "ล้างแคชบันทึกของบัญชีนี้แล้ว",
            ["gacha.sync.partialError"] = "ซิงก์เสร็จ แต่ {0} พูลล้มเหลว",
            ["notice.group.announcements"] = "ประกาศ",
            ["notice.group.news"] = "ข่าวสาร",
            ["notice.group.events"] = "กิจกรรม",
        },
        Host: new(StringComparer.Ordinal)
        {
            ["lang:GameSelector_IntroPackDefault.th"] = "เลือกเซิร์ฟเวอร์ด้านล่างเพื่อเข้าเกม",
        });
}
