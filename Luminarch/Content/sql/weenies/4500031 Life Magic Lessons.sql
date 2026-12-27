-- Luminarch: lessons. What the Professor of Life Magic (53384) teaches, one lesson for each level of spells. See Luminarch/LESSONS.md

DELETE FROM `weenie` WHERE `class_Id` = 4500031;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500031, 'lum4500031-lessonlife1', 1, '2026-12-27 00:00:00') /* Generic */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500031, 1, 8192) /* ItemType - Writable */
     , (4500031, 5, 0) /* EncumbranceVal */
     , (4500031, 16, 1) /* ItemUseable - No */
     , (4500031, 18, 2048) /* UiEffects - Piercing. Its color is that of the number and the outline, which are black without one */
     , (4500031, 19, 5000) /* Value */
     , (4500031, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500031, 22, False) /* Inscribable */
     , (4500031, 51, True) /* VendorService */
     , (4500031, 45002, True) /* Lesson */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500031, 1, 'Life Magic I') /* Name */
     , (4500031, 16, 'Teaches the 57 Life spells of level 1 as soon as you buy it. You need no skill in Life Magic to learn them.') /* LongDesc */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500031, 1, 0x02000155) /* Setup */
     , (4500031, 3, 0x20000014) /* SoundTable */
     , (4500031, 8, 0x06003543) /* Icon */
     , (4500031, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500031, 50, 0x06006C34) /* IconOverlay - 1 */;

INSERT INTO `weenie_properties_spell_book` (`object_Id`, `spell`, `probability`)
VALUES (4500031, 23, 2) /* Armor Other I */
     , (4500031, 24, 2) /* Armor Self I */
     , (4500031, 1195, 2) /* Enfeeble Other I */
     , (4500031, 7, 2) /* Harm Other I */
     , (4500031, 5, 2) /* Heal Other I */
     , (4500031, 6, 2) /* Heal Self I */
     , (4500031, 25, 2) /* Imperil Other I */
     , (4500031, 1219, 2) /* Mana Drain Other I */
     , (4500031, 1183, 2) /* Revitalize Other I */
     , (4500031, 1177, 2) /* Revitalize Self I */
     , (4500031, 194, 2) /* Exhaustion Other I */
     , (4500031, 171, 2) /* Fester Other I */
     , (4500031, 218, 2) /* Mana Depletion Other I */
     , (4500031, 206, 2) /* Mana Renewal Other I */
     , (4500031, 212, 2) /* Mana Renewal Self I */
     , (4500031, 159, 2) /* Regeneration Other I */
     , (4500031, 165, 2) /* Regeneration Self I */
     , (4500031, 53, 2) /* Rejuvenation Other I */
     , (4500031, 54, 2) /* Rejuvenation Self I */
     , (4500031, 1237, 2) /* Drain Health Other I */
     , (4500031, 1260, 2) /* Drain Mana Other I */
     , (4500031, 1249, 2) /* Drain Stamina Other I */
     , (4500031, 1278, 2) /* Health to Mana Self I */
     , (4500031, 1272, 2) /* Health to Stamina Self I */
     , (4500031, 1225, 2) /* Infuse Health Other I */
     , (4500031, 9, 2) /* Infuse Mana Other I */
     , (4500031, 1243, 2) /* Infuse Stamina Other I */
     , (4500031, 1290, 2) /* Mana to Health Self I */
     , (4500031, 1296, 2) /* Mana to Stamina Self I */
     , (4500031, 1664, 2) /* Stamina to Health Self I */
     , (4500031, 1676, 2) /* Stamina to Mana Self I */
     , (4500031, 509, 2) /* Acid Protection Other I */
     , (4500031, 515, 2) /* Acid Protection Self I */
     , (4500031, 521, 2) /* Acid Vulnerability Other I */
     , (4500031, 1115, 2) /* Blade Protection Other I */
     , (4500031, 1109, 2) /* Blade Protection Self I */
     , (4500031, 1127, 2) /* Blade Vulnerability Other I */
     , (4500031, 1024, 2) /* Bludgeoning Protection Other I */
     , (4500031, 1018, 2) /* Bludgeoning Protection Self I */
     , (4500031, 1048, 2) /* Bludgeoning Vulnerability Other I */
     , (4500031, 1036, 2) /* Cold Protection Other I */
     , (4500031, 1030, 2) /* Cold Protection Self I */
     , (4500031, 1060, 2) /* Cold Vulnerability Other I */
     , (4500031, 19, 2) /* Fire Protection Other I */
     , (4500031, 20, 2) /* Fire Protection Self I */
     , (4500031, 21, 2) /* Fire Vulnerability Other I */
     , (4500031, 1072, 2) /* Lightning Protection Other I */
     , (4500031, 1066, 2) /* Lightning Protection Self I */
     , (4500031, 1084, 2) /* Lightning Vulnerability Other I */
     , (4500031, 1139, 2) /* Piercing Protection Other I */
     , (4500031, 1133, 2) /* Piercing Protection Self I */
     , (4500031, 1151, 2) /* Piercing Vulnerability Other I */
     , (4500031, 2760, 2) /* Martyr's Hecatomb I */
     , (4500031, 2774, 2) /* Martyr's Blight I */
     , (4500031, 2767, 2) /* Martyr's Tenacity I */
     , (4500031, 1960, 2) /* Evaporate Life Magic Self */
     , (4500031, 1957, 2) /* Evaporate Life Magic Other */;

DELETE FROM `weenie` WHERE `class_Id` = 4500032;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500032, 'lum4500032-lessonlife2', 1, '2026-12-27 00:00:00') /* Generic */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500032, 1, 8192) /* ItemType - Writable */
     , (4500032, 5, 0) /* EncumbranceVal */
     , (4500032, 16, 1) /* ItemUseable - No */
     , (4500032, 18, 2048) /* UiEffects - Piercing. Its color is that of the number and the outline, which are black without one */
     , (4500032, 19, 15000) /* Value */
     , (4500032, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500032, 22, False) /* Inscribable */
     , (4500032, 51, True) /* VendorService */
     , (4500032, 45002, True) /* Lesson */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500032, 1, 'Life Magic II') /* Name */
     , (4500032, 16, 'Teaches the 57 Life spells of level 2 as soon as you buy it. You need no skill in Life Magic to learn them.') /* LongDesc */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500032, 1, 0x02000155) /* Setup */
     , (4500032, 3, 0x20000014) /* SoundTable */
     , (4500032, 8, 0x06003543) /* Icon */
     , (4500032, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500032, 50, 0x06006C35) /* IconOverlay - 2 */;

INSERT INTO `weenie_properties_spell_book` (`object_Id`, `spell`, `probability`)
VALUES (4500032, 1313, 2) /* Armor Other II */
     , (4500032, 1308, 2) /* Armor Self II */
     , (4500032, 1196, 2) /* Enfeeble Other II */
     , (4500032, 1172, 2) /* Harm Other II */
     , (4500032, 1162, 2) /* Heal Other II */
     , (4500032, 1157, 2) /* Heal Self II */
     , (4500032, 1323, 2) /* Imperil Other II */
     , (4500032, 1220, 2) /* Mana Drain Other II */
     , (4500032, 1184, 2) /* Revitalize Other II */
     , (4500032, 1178, 2) /* Revitalize Self II */
     , (4500032, 195, 2) /* Exhaustion Other II */
     , (4500032, 172, 2) /* Fester Other II */
     , (4500032, 219, 2) /* Mana Depletion Other II */
     , (4500032, 207, 2) /* Mana Renewal Other II */
     , (4500032, 213, 2) /* Mana Renewal Self II */
     , (4500032, 160, 2) /* Regeneration Other II */
     , (4500032, 166, 2) /* Regeneration Self II */
     , (4500032, 184, 2) /* Rejuvenation Other II */
     , (4500032, 189, 2) /* Rejuvenation Self II */
     , (4500032, 1238, 2) /* Drain Health Other II */
     , (4500032, 1261, 2) /* Drain Mana Other II */
     , (4500032, 1250, 2) /* Drain Stamina Other II */
     , (4500032, 1279, 2) /* Health to Mana Self II */
     , (4500032, 1273, 2) /* Health to Stamina Self II */
     , (4500032, 1226, 2) /* Infuse Health Other II */
     , (4500032, 1255, 2) /* Infuse Mana Other II */
     , (4500032, 1244, 2) /* Infuse Stamina Other II */
     , (4500032, 1291, 2) /* Mana to Health Self II */
     , (4500032, 1297, 2) /* Mana to Stamina Self II */
     , (4500032, 1665, 2) /* Stamina to Health Self II */
     , (4500032, 1677, 2) /* Stamina to Mana Self II */
     , (4500032, 510, 2) /* Acid Protection Other II */
     , (4500032, 516, 2) /* Acid Protection Self II */
     , (4500032, 522, 2) /* Acid Vulnerability Other II */
     , (4500032, 1116, 2) /* Blade Protection Other II */
     , (4500032, 1110, 2) /* Blade Protection Self II */
     , (4500032, 1128, 2) /* Blade Vulnerability Other II */
     , (4500032, 1025, 2) /* Bludgeoning Protection Other II */
     , (4500032, 1019, 2) /* Bludgeoning Protection Self II */
     , (4500032, 1049, 2) /* Bludgeoning Vulnerability Other II */
     , (4500032, 1037, 2) /* Cold Protection Other II */
     , (4500032, 1031, 2) /* Cold Protection Self II */
     , (4500032, 1061, 2) /* Cold Vulnerability Other II */
     , (4500032, 810, 2) /* Fire Protection Other II */
     , (4500032, 1090, 2) /* Fire Protection Self II */
     , (4500032, 1104, 2) /* Fire Vulnerability Other II */
     , (4500032, 1073, 2) /* Lightning Protection Other II */
     , (4500032, 1067, 2) /* Lightning Protection Self II */
     , (4500032, 1085, 2) /* Lightning Vulnerability Other II */
     , (4500032, 1140, 2) /* Piercing Protection Other II */
     , (4500032, 1134, 2) /* Piercing Protection Self II */
     , (4500032, 1152, 2) /* Piercing Vulnerability Other II */
     , (4500032, 2761, 2) /* Martyr's Hecatomb II */
     , (4500032, 2775, 2) /* Martyr's Blight II */
     , (4500032, 2768, 2) /* Martyr's Tenacity II */
     , (4500032, 1966, 2) /* Extinguish Life Magic Self */
     , (4500032, 1963, 2) /* Extinguish Life Magic Other */;

DELETE FROM `weenie` WHERE `class_Id` = 4500033;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500033, 'lum4500033-lessonlife3', 1, '2026-12-27 00:00:00') /* Generic */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500033, 1, 8192) /* ItemType - Writable */
     , (4500033, 5, 0) /* EncumbranceVal */
     , (4500033, 16, 1) /* ItemUseable - No */
     , (4500033, 18, 2048) /* UiEffects - Piercing. Its color is that of the number and the outline, which are black without one */
     , (4500033, 19, 75000) /* Value */
     , (4500033, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500033, 22, False) /* Inscribable */
     , (4500033, 51, True) /* VendorService */
     , (4500033, 45002, True) /* Lesson */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500033, 1, 'Life Magic III') /* Name */
     , (4500033, 16, 'Teaches the 57 Life spells of level 3 as soon as you buy it. You need no skill in Life Magic to learn them.') /* LongDesc */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500033, 1, 0x02000155) /* Setup */
     , (4500033, 3, 0x20000014) /* SoundTable */
     , (4500033, 8, 0x06003543) /* Icon */
     , (4500033, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500033, 50, 0x06006C36) /* IconOverlay - 3 */;

INSERT INTO `weenie_properties_spell_book` (`object_Id`, `spell`, `probability`)
VALUES (4500033, 1314, 2) /* Armor Other III */
     , (4500033, 1309, 2) /* Armor Self III */
     , (4500033, 1197, 2) /* Enfeeble Other III */
     , (4500033, 1173, 2) /* Harm Other III */
     , (4500033, 1163, 2) /* Heal Other III */
     , (4500033, 1158, 2) /* Heal Self III */
     , (4500033, 1324, 2) /* Imperil Other III */
     , (4500033, 1221, 2) /* Mana Drain Other III */
     , (4500033, 1185, 2) /* Revitalize Other III */
     , (4500033, 1179, 2) /* Revitalize Self III */
     , (4500033, 196, 2) /* Exhaustion Other III */
     , (4500033, 173, 2) /* Fester Other III */
     , (4500033, 220, 2) /* Mana Depletion Other III */
     , (4500033, 208, 2) /* Mana Renewal Other III */
     , (4500033, 214, 2) /* Mana Renewal Self III */
     , (4500033, 161, 2) /* Regeneration Other III */
     , (4500033, 167, 2) /* Regeneration Self III */
     , (4500033, 185, 2) /* Rejuvenation Other III */
     , (4500033, 190, 2) /* Rejuvenation Self III */
     , (4500033, 1239, 2) /* Drain Health Other III */
     , (4500033, 1262, 2) /* Drain Mana Other III */
     , (4500033, 1251, 2) /* Drain Stamina Other III */
     , (4500033, 1280, 2) /* Health to Mana Self III */
     , (4500033, 1274, 2) /* Health to Stamina Self III */
     , (4500033, 1227, 2) /* Infuse Health Other III */
     , (4500033, 1256, 2) /* Infuse Mana Other III */
     , (4500033, 1245, 2) /* Infuse Stamina Other III */
     , (4500033, 1292, 2) /* Mana to Health Self III */
     , (4500033, 1298, 2) /* Mana to Stamina Self III */
     , (4500033, 1666, 2) /* Stamina to Health Self III */
     , (4500033, 1678, 2) /* Stamina to Mana Self III */
     , (4500033, 511, 2) /* Acid Protection Other III */
     , (4500033, 517, 2) /* Acid Protection Self III */
     , (4500033, 523, 2) /* Acid Vulnerability Other III */
     , (4500033, 1117, 2) /* Blade Protection Other III */
     , (4500033, 1111, 2) /* Blade Protection Self III */
     , (4500033, 1129, 2) /* Blade Vulnerability Other III */
     , (4500033, 1026, 2) /* Bludgeoning Protection Other III */
     , (4500033, 1020, 2) /* Bludgeoning Protection Self III */
     , (4500033, 1050, 2) /* Bludgeoning Vulnerability Other III */
     , (4500033, 1038, 2) /* Cold Protection Other III */
     , (4500033, 1032, 2) /* Cold Protection Self III */
     , (4500033, 1062, 2) /* Cold Vulnerability Other III */
     , (4500033, 836, 2) /* Fire Protection Other III */
     , (4500033, 1091, 2) /* Fire Protection Self III */
     , (4500033, 1105, 2) /* Fire Vulnerability Other III */
     , (4500033, 1074, 2) /* Lightning Protection Other III */
     , (4500033, 1068, 2) /* Lightning Protection Self III */
     , (4500033, 1086, 2) /* Lightning Vulnerability Other III */
     , (4500033, 1141, 2) /* Piercing Protection Other III */
     , (4500033, 1135, 2) /* Piercing Protection Self III */
     , (4500033, 1153, 2) /* Piercing Vulnerability Other III */
     , (4500033, 2762, 2) /* Martyr's Hecatomb III */
     , (4500033, 2776, 2) /* Martyr's Blight III */
     , (4500033, 2769, 2) /* Martyr's Tenacity III */
     , (4500033, 1972, 2) /* Cleanse Life Magic Self */
     , (4500033, 1969, 2) /* Cleanse Life Magic Other */;

DELETE FROM `weenie` WHERE `class_Id` = 4500034;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500034, 'lum4500034-lessonlife4', 1, '2026-12-27 00:00:00') /* Generic */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500034, 1, 8192) /* ItemType - Writable */
     , (4500034, 5, 0) /* EncumbranceVal */
     , (4500034, 16, 1) /* ItemUseable - No */
     , (4500034, 18, 2048) /* UiEffects - Piercing. Its color is that of the number and the outline, which are black without one */
     , (4500034, 19, 250000) /* Value */
     , (4500034, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500034, 22, False) /* Inscribable */
     , (4500034, 51, True) /* VendorService */
     , (4500034, 45002, True) /* Lesson */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500034, 1, 'Life Magic IV') /* Name */
     , (4500034, 16, 'Teaches the 57 Life spells of level 4 as soon as you buy it. You need no skill in Life Magic to learn them.') /* LongDesc */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500034, 1, 0x02000155) /* Setup */
     , (4500034, 3, 0x20000014) /* SoundTable */
     , (4500034, 8, 0x06003543) /* Icon */
     , (4500034, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500034, 50, 0x06006C37) /* IconOverlay - 4 */;

INSERT INTO `weenie_properties_spell_book` (`object_Id`, `spell`, `probability`)
VALUES (4500034, 1315, 2) /* Armor Other IV */
     , (4500034, 1310, 2) /* Armor Self IV */
     , (4500034, 1198, 2) /* Enfeeble Other IV */
     , (4500034, 1174, 2) /* Harm Other IV */
     , (4500034, 1164, 2) /* Heal Other IV */
     , (4500034, 1159, 2) /* Heal Self IV */
     , (4500034, 1325, 2) /* Imperil Other IV */
     , (4500034, 1222, 2) /* Mana Drain Other IV */
     , (4500034, 1186, 2) /* Revitalize Other IV */
     , (4500034, 1180, 2) /* Revitalize Self IV */
     , (4500034, 197, 2) /* Exhaustion Other IV */
     , (4500034, 174, 2) /* Fester Other IV */
     , (4500034, 221, 2) /* Mana Depletion Other IV */
     , (4500034, 209, 2) /* Mana Renewal Other IV */
     , (4500034, 215, 2) /* Mana Renewal Self IV */
     , (4500034, 162, 2) /* Regeneration Other IV */
     , (4500034, 168, 2) /* Regeneration Self IV */
     , (4500034, 186, 2) /* Rejuvenation Other IV */
     , (4500034, 191, 2) /* Rejuvenation Self IV */
     , (4500034, 1240, 2) /* Drain Health Other IV */
     , (4500034, 1263, 2) /* Drain Mana Other IV */
     , (4500034, 1252, 2) /* Drain Stamina Other IV */
     , (4500034, 1702, 2) /* Health to Mana Self IV */
     , (4500034, 1275, 2) /* Health to Stamina Self IV */
     , (4500034, 1228, 2) /* Infuse Health Other IV */
     , (4500034, 1257, 2) /* Infuse Mana Other IV */
     , (4500034, 1246, 2) /* Infuse Stamina Other IV */
     , (4500034, 1293, 2) /* Mana to Health Self IV */
     , (4500034, 1299, 2) /* Mana to Stamina Self IV */
     , (4500034, 1667, 2) /* Stamina to Health Self IV */
     , (4500034, 1679, 2) /* Stamina to Mana Self IV */
     , (4500034, 512, 2) /* Acid Protection Other IV */
     , (4500034, 518, 2) /* Acid Protection Self IV */
     , (4500034, 524, 2) /* Acid Vulnerability Other IV */
     , (4500034, 1118, 2) /* Blade Protection Other IV */
     , (4500034, 1112, 2) /* Blade Protection Self IV */
     , (4500034, 1130, 2) /* Blade Vulnerability Other IV */
     , (4500034, 1027, 2) /* Bludgeoning Protection Other IV */
     , (4500034, 1021, 2) /* Bludgeoning Protection Self IV */
     , (4500034, 1051, 2) /* Bludgeoning Vulnerability Other IV */
     , (4500034, 1039, 2) /* Cold Protection Other IV */
     , (4500034, 1033, 2) /* Cold Protection Self IV */
     , (4500034, 1063, 2) /* Cold Vulnerability Other IV */
     , (4500034, 849, 2) /* Fire Protection Other IV */
     , (4500034, 1092, 2) /* Fire Protection Self IV */
     , (4500034, 1106, 2) /* Fire Vulnerability Other IV */
     , (4500034, 1075, 2) /* Lightning Protection Other IV */
     , (4500034, 1069, 2) /* Lightning Protection Self IV */
     , (4500034, 1087, 2) /* Lightning Vulnerability Other IV */
     , (4500034, 1142, 2) /* Piercing Protection Other IV */
     , (4500034, 1136, 2) /* Piercing Protection Self IV */
     , (4500034, 1154, 2) /* Piercing Vulnerability Other IV */
     , (4500034, 2763, 2) /* Martyr's Hecatomb IV */
     , (4500034, 2777, 2) /* Martyr's Blight IV */
     , (4500034, 2770, 2) /* Martyr's Tenacity IV */
     , (4500034, 1978, 2) /* Devour Life Magic Self */
     , (4500034, 1975, 2) /* Devour Life Magic Other */;

DELETE FROM `weenie` WHERE `class_Id` = 4500035;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500035, 'lum4500035-lessonlife5', 1, '2026-12-27 00:00:00') /* Generic */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500035, 1, 8192) /* ItemType - Writable */
     , (4500035, 5, 0) /* EncumbranceVal */
     , (4500035, 16, 1) /* ItemUseable - No */
     , (4500035, 18, 2048) /* UiEffects - Piercing. Its color is that of the number and the outline, which are black without one */
     , (4500035, 19, 500000) /* Value */
     , (4500035, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500035, 22, False) /* Inscribable */
     , (4500035, 51, True) /* VendorService */
     , (4500035, 45002, True) /* Lesson */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500035, 1, 'Life Magic V') /* Name */
     , (4500035, 16, 'Teaches the 57 Life spells of level 5 as soon as you buy it. You need no skill in Life Magic to learn them.') /* LongDesc */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500035, 1, 0x02000155) /* Setup */
     , (4500035, 3, 0x20000014) /* SoundTable */
     , (4500035, 8, 0x06003543) /* Icon */
     , (4500035, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500035, 50, 0x06006C38) /* IconOverlay - 5 */;

INSERT INTO `weenie_properties_spell_book` (`object_Id`, `spell`, `probability`)
VALUES (4500035, 1316, 2) /* Armor Other V */
     , (4500035, 1311, 2) /* Armor Self V */
     , (4500035, 1199, 2) /* Enfeeble Other V */
     , (4500035, 1175, 2) /* Harm Other V */
     , (4500035, 1165, 2) /* Heal Other V */
     , (4500035, 1160, 2) /* Heal Self V */
     , (4500035, 1326, 2) /* Imperil Other V */
     , (4500035, 1223, 2) /* Mana Drain Other V */
     , (4500035, 1187, 2) /* Revitalize Other V */
     , (4500035, 1181, 2) /* Revitalize Self V */
     , (4500035, 198, 2) /* Exhaustion Other V */
     , (4500035, 175, 2) /* Fester Other V */
     , (4500035, 222, 2) /* Mana Depletion Other V */
     , (4500035, 210, 2) /* Mana Renewal Other V */
     , (4500035, 216, 2) /* Mana Renewal Self V */
     , (4500035, 163, 2) /* Regeneration Other V */
     , (4500035, 169, 2) /* Regeneration Self V */
     , (4500035, 187, 2) /* Rejuvenation Other V */
     , (4500035, 192, 2) /* Rejuvenation Self V */
     , (4500035, 1241, 2) /* Drain Health Other V */
     , (4500035, 1264, 2) /* Drain Mana Other V */
     , (4500035, 1253, 2) /* Drain Stamina Other V */
     , (4500035, 1703, 2) /* Health to Mana Self V */
     , (4500035, 1276, 2) /* Health to Stamina Self V */
     , (4500035, 1229, 2) /* Infuse Health Other V */
     , (4500035, 1258, 2) /* Infuse Mana Other V */
     , (4500035, 1247, 2) /* Infuse Stamina Other V */
     , (4500035, 1294, 2) /* Mana to Health Self V */
     , (4500035, 1300, 2) /* Mana to Stamina Self V */
     , (4500035, 1668, 2) /* Stamina to Health Self V */
     , (4500035, 1680, 2) /* Stamina to Mana Self V */
     , (4500035, 513, 2) /* Acid Protection Other V */
     , (4500035, 519, 2) /* Acid Protection Self V */
     , (4500035, 525, 2) /* Acid Vulnerability Other V */
     , (4500035, 1119, 2) /* Blade Protection Other V */
     , (4500035, 1113, 2) /* Blade Protection Self V */
     , (4500035, 1131, 2) /* Blade Vulnerability Other V */
     , (4500035, 1028, 2) /* Bludgeoning Protection Other V */
     , (4500035, 1022, 2) /* Bludgeoning Protection Self V */
     , (4500035, 1052, 2) /* Bludgeoning Vulnerability Other V */
     , (4500035, 1040, 2) /* Cold Protection Other V */
     , (4500035, 1034, 2) /* Cold Protection Self V */
     , (4500035, 1064, 2) /* Cold Vulnerability Other V */
     , (4500035, 1095, 2) /* Fire Protection Other V */
     , (4500035, 1093, 2) /* Fire Protection Self V */
     , (4500035, 1107, 2) /* Fire Vulnerability Other V */
     , (4500035, 1076, 2) /* Lightning Protection Other V */
     , (4500035, 1070, 2) /* Lightning Protection Self V */
     , (4500035, 1088, 2) /* Lightning Vulnerability Other V */
     , (4500035, 1143, 2) /* Piercing Protection Other V */
     , (4500035, 1137, 2) /* Piercing Protection Self V */
     , (4500035, 1155, 2) /* Piercing Vulnerability Other V */
     , (4500035, 2764, 2) /* Martyr's Hecatomb V */
     , (4500035, 2778, 2) /* Martyr's Blight V */
     , (4500035, 2771, 2) /* Martyr's Tenacity V */
     , (4500035, 1984, 2) /* Purge Life Magic Self */
     , (4500035, 1981, 2) /* Purge Life Magic Other */;

DELETE FROM `weenie` WHERE `class_Id` = 4500036;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500036, 'lum4500036-lessonlife6', 1, '2026-12-27 00:00:00') /* Generic */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500036, 1, 8192) /* ItemType - Writable */
     , (4500036, 5, 0) /* EncumbranceVal */
     , (4500036, 16, 1) /* ItemUseable - No */
     , (4500036, 18, 2048) /* UiEffects - Piercing. Its color is that of the number and the outline, which are black without one */
     , (4500036, 19, 3000000) /* Value */
     , (4500036, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500036, 22, False) /* Inscribable */
     , (4500036, 51, True) /* VendorService */
     , (4500036, 45002, True) /* Lesson */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500036, 1, 'Life Magic VI') /* Name */
     , (4500036, 16, 'Teaches the 57 Life spells of level 6 as soon as you buy it. You need no skill in Life Magic to learn them.') /* LongDesc */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500036, 1, 0x02000155) /* Setup */
     , (4500036, 3, 0x20000014) /* SoundTable */
     , (4500036, 8, 0x06003543) /* Icon */
     , (4500036, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500036, 50, 0x06006C39) /* IconOverlay - 6 */;

INSERT INTO `weenie_properties_spell_book` (`object_Id`, `spell`, `probability`)
VALUES (4500036, 1317, 2) /* Armor Other VI */
     , (4500036, 1312, 2) /* Armor Self VI */
     , (4500036, 1200, 2) /* Enfeeble Other VI */
     , (4500036, 1176, 2) /* Harm Other VI */
     , (4500036, 1166, 2) /* Heal Other VI */
     , (4500036, 1161, 2) /* Heal Self VI */
     , (4500036, 1327, 2) /* Imperil Other VI */
     , (4500036, 1224, 2) /* Mana Drain Other VI */
     , (4500036, 1188, 2) /* Revitalize Other VI */
     , (4500036, 1182, 2) /* Revitalize Self VI */
     , (4500036, 199, 2) /* Exhaustion Other VI */
     , (4500036, 176, 2) /* Fester Other VI */
     , (4500036, 223, 2) /* Mana Depletion Other VI */
     , (4500036, 211, 2) /* Mana Renewal Other VI */
     , (4500036, 217, 2) /* Mana Renewal Self VI */
     , (4500036, 164, 2) /* Regeneration Other VI */
     , (4500036, 170, 2) /* Regeneration Self VI */
     , (4500036, 188, 2) /* Rejuvenation Other VI */
     , (4500036, 193, 2) /* Rejuvenation Self VI */
     , (4500036, 1242, 2) /* Drain Health Other VI */
     , (4500036, 1265, 2) /* Drain Mana Other VI */
     , (4500036, 1254, 2) /* Drain Stamina Other VI */
     , (4500036, 1704, 2) /* Health to Mana Self VI */
     , (4500036, 1277, 2) /* Health to Stamina Self VI */
     , (4500036, 1230, 2) /* Infuse Health Other VI */
     , (4500036, 1259, 2) /* Infuse Mana Other VI */
     , (4500036, 1248, 2) /* Infuse Stamina Other VI */
     , (4500036, 1295, 2) /* Mana to Health Self VI */
     , (4500036, 1301, 2) /* Mana to Stamina Self VI */
     , (4500036, 1669, 2) /* Stamina to Health Self VI */
     , (4500036, 1681, 2) /* Stamina to Mana Self VI */
     , (4500036, 514, 2) /* Acid Protection Other VI */
     , (4500036, 520, 2) /* Acid Protection Self VI */
     , (4500036, 526, 2) /* Acid Vulnerability Other VI */
     , (4500036, 1120, 2) /* Blade Protection Other VI */
     , (4500036, 1114, 2) /* Blade Protection Self VI */
     , (4500036, 1132, 2) /* Blade Vulnerability Other VI */
     , (4500036, 1029, 2) /* Bludgeoning Protection Other VI */
     , (4500036, 1023, 2) /* Bludgeoning Protection Self VI */
     , (4500036, 1053, 2) /* Bludgeoning Vulnerability Other VI */
     , (4500036, 1041, 2) /* Cold Protection Other VI */
     , (4500036, 1035, 2) /* Cold Protection Self VI */
     , (4500036, 1065, 2) /* Cold Vulnerability Other VI */
     , (4500036, 1096, 2) /* Fire Protection Other VI */
     , (4500036, 1094, 2) /* Fire Protection Self VI */
     , (4500036, 1108, 2) /* Fire Vulnerability Other VI */
     , (4500036, 1077, 2) /* Lightning Protection Other VI */
     , (4500036, 1071, 2) /* Lightning Protection Self VI */
     , (4500036, 1089, 2) /* Lightning Vulnerability Other VI */
     , (4500036, 1144, 2) /* Piercing Protection Other VI */
     , (4500036, 1138, 2) /* Piercing Protection Self VI */
     , (4500036, 1156, 2) /* Piercing Vulnerability Other VI */
     , (4500036, 2765, 2) /* Martyr's Hecatomb VI */
     , (4500036, 2779, 2) /* Martyr's Blight VI */
     , (4500036, 2772, 2) /* Martyr's Tenacity VI */
     , (4500036, 1990, 2) /* Nullify Life Magic Self */
     , (4500036, 1987, 2) /* Nullify Life Magic Other */;

DELETE FROM `weenie` WHERE `class_Id` = 4500037;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500037, 'lum4500037-lessonlife7', 1, '2026-12-27 00:00:00') /* Generic */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500037, 1, 8192) /* ItemType - Writable */
     , (4500037, 5, 0) /* EncumbranceVal */
     , (4500037, 16, 1) /* ItemUseable - No */
     , (4500037, 18, 2048) /* UiEffects - Piercing. Its color is that of the number and the outline, which are black without one */
     , (4500037, 19, 6000000) /* Value */
     , (4500037, 93, 1044) /* PhysicsState */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500037, 22, False) /* Inscribable */
     , (4500037, 51, True) /* VendorService */
     , (4500037, 45002, True) /* Lesson */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500037, 1, 'Life Magic VII') /* Name */
     , (4500037, 16, 'Teaches the 57 Life spells of level 7 as soon as you buy it. You need no skill in Life Magic to learn them.') /* LongDesc */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500037, 1, 0x02000155) /* Setup */
     , (4500037, 3, 0x20000014) /* SoundTable */
     , (4500037, 8, 0x06003543) /* Icon */
     , (4500037, 22, 0x3400002B) /* PhysicsEffectTable */
     , (4500037, 50, 0x06006C3A) /* IconOverlay - 7 */;

INSERT INTO `weenie_properties_spell_book` (`object_Id`, `spell`, `probability`)
VALUES (4500037, 2052, 2) /* Executor's Boon */
     , (4500037, 2053, 2) /* Executor's Blessing */
     , (4500037, 2062, 2) /* Anemia */
     , (4500037, 2070, 2) /* Heart Rend */
     , (4500037, 2072, 2) /* Adja's Gift */
     , (4500037, 2073, 2) /* Adja's Intervention */
     , (4500037, 2074, 2) /* Gossamer Flesh */
     , (4500037, 2078, 2) /* Void's Call */
     , (4500037, 2082, 2) /* Replenish */
     , (4500037, 2083, 2) /* Robustification */
     , (4500037, 2176, 2) /* Enervation */
     , (4500037, 2178, 2) /* Decrepitude's Grasp */
     , (4500037, 2180, 2) /* Energy Flux */
     , (4500037, 2182, 2) /* Battlemage's Boon */
     , (4500037, 2183, 2) /* Battlemage's Blessing */
     , (4500037, 2184, 2) /* Hydra's Head */
     , (4500037, 2185, 2) /* Robustify */
     , (4500037, 2186, 2) /* Tenaciousness */
     , (4500037, 2187, 2) /* Unflinching Persistence */
     , (4500037, 2328, 2) /* Vitality Siphon */
     , (4500037, 2329, 2) /* Essence Void */
     , (4500037, 2330, 2) /* Vigor Siphon */
     , (4500037, 2332, 2) /* Cannibalize */
     , (4500037, 2334, 2) /* Self Sacrifice */
     , (4500037, 2335, 2) /* Gift of Vitality */
     , (4500037, 2336, 2) /* Gift of Essence */
     , (4500037, 2337, 2) /* Gift of Vigor */
     , (4500037, 2339, 2) /* Energize Vitality */
     , (4500037, 2341, 2) /* Energize Vigor */
     , (4500037, 2343, 2) /* Rushed Recovery */
     , (4500037, 2345, 2) /* Meditative Trance */
     , (4500037, 2148, 2) /* Caustic Boon */
     , (4500037, 2149, 2) /* Caustic Blessing */
     , (4500037, 2162, 2) /* Olthoi's Gift */
     , (4500037, 2150, 2) /* Boon of the Blade Turner */
     , (4500037, 2151, 2) /* Blessing of the Blade Turner */
     , (4500037, 2164, 2) /* Swordsman's Gift */
     , (4500037, 2152, 2) /* Boon of the Mace Turner */
     , (4500037, 2153, 2) /* Blessing of the Mace Turner */
     , (4500037, 2166, 2) /* Tusker's Gift */
     , (4500037, 2154, 2) /* Icy Boon */
     , (4500037, 2155, 2) /* Icy Blessing */
     , (4500037, 2168, 2) /* Gelidite's Gift */
     , (4500037, 2156, 2) /* Fiery Boon */
     , (4500037, 2157, 2) /* Fiery Blessing */
     , (4500037, 2170, 2) /* Inferno's Gift */
     , (4500037, 2158, 2) /* Storm's Boon */
     , (4500037, 2159, 2) /* Storm's Blessing */
     , (4500037, 2172, 2) /* Astyrrian's Gift */
     , (4500037, 2160, 2) /* Boon of the Arrow Turner */
     , (4500037, 2161, 2) /* Blessing of the Arrow Turner */
     , (4500037, 2174, 2) /* Archer's Gift */
     , (4500037, 2766, 2) /* Martyr's Hecatomb VII */
     , (4500037, 2780, 2) /* Martyr's Blight VII */
     , (4500037, 2773, 2) /* Martyr's Tenacity VII */
     , (4500037, 3194, 2) /* Eradicate Life Magic Self */
     , (4500037, 3193, 2) /* Eradicate Life Magic Other */;
