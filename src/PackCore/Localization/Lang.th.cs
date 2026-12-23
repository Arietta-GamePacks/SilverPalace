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

            ["home.title"] = "Silver Palace",
            ["home.subtitle"] = "แฟ้มนักสืบ · ตัวเรียกเกม",
            ["home.launch"] = "เริ่มเกม",
            ["home.launching"] = "กำลังเริ่ม…",
            ["home.running"] = "เกมกำลังทำงาน",
            ["home.playtime"] = "เวลาเล่น",
            ["home.playtime.session"] = "รอบนี้",
            ["home.playtime.total"] = "รวม",
            ["home.playtime.footer"] = "เวลาเล่นนับเฉพาะรอบที่เริ่มผ่านตัวเรียกเกมนี้เท่านั้น",
            ["home.launch.failed"] = "เริ่มไม่สำเร็จ",
            ["home.launch.failedFallback"] = "เริ่มโดยตรงไม่สำเร็จ กำลังสลับไปยังตัวเรียกเกมอย่างเป็นทางการ…",
            ["home.launch.noPath"] = "ยังไม่ได้ตั้งค่าเส้นทางเกม — โปรดระบุตำแหน่งเกมในการตั้งค่าก่อน",
            ["home.gacha.title"] = "ประวัติการสุ่ม",
            ["home.gacha.hint"] = "ซิงค์ประวัติการสุ่มและดู 5★ กับความคืบหน้าการันตี",
            ["home.gacha.empty"] = "ยังไม่มีประวัติที่ซิงค์",
            ["home.gacha.open"] = "ดูประวัติ",
            ["home.status.ready"] = "พร้อม",
            ["home.status.notInstalled"] = "ยังไม่ได้ติดตั้ง",

            ["provider.error.noGameDir"] = "ยังไม่ได้ตั้งค่าเส้นทางเกม โปรดระบุตำแหน่งเกมในการตั้งค่า",
            ["provider.error.exeMissing"] = "ไม่พบไฟล์เกม โปรดตรวจสอบว่าติดตั้งเกมถูกต้อง",
            ["provider.error.memName"] = "สร้างหน่วยความจำร่วมสำหรับเริ่มเกมไม่สำเร็จ",
            ["provider.error.payload"] = "ข้อมูลเริ่มเกมใหญ่เกินไปสำหรับหน่วยความจำร่วม",
            ["provider.error.launchFailed"] = "เริ่มเกมไม่สำเร็จ",
            ["menu.home"] = "หน้าแรก",
            ["menu.gacha"] = "ประวัติการสุ่ม",
            ["notice.group.announcements"] = "ประกาศ",
            ["notice.group.news"] = "ข่าวสาร",
            ["notice.group.events"] = "กิจกรรม",
        },
        Host: new(StringComparer.Ordinal)
        {
            ["lang:GameSelector_IntroPackDefault.th"] = "เลือกเซิร์ฟเวอร์ด้านล่างเพื่อเข้าเกม",
        });
}
