-- Luminarch: milestone rewards. For milestone 1, after the Pathwarden Robe. Covers the head as well. Protects like an average suit of loot from tier 2 to 3. See Luminarch/MILESTONE-GEAR.md
DELETE FROM `weenie` WHERE `class_Id` = 4500121;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500121, 'lum4500121-lightwardenrobe', 2, '2026-12-29 00:00:00') /* Clothing */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500121, 1, 4)
     , (4500121, 3, 90)
     , (4500121, 4, 98048)
     , (4500121, 5, 200)
     , (4500121, 9, 32513)
     , (4500121, 16, 1)
     , (4500121, 19, 0)
     , (4500121, 28, 200)
     , (4500121, 33, 1)
     , (4500121, 93, 1044)
     , (4500121, 106, 200)
     , (4500121, 107, 1500)
     , (4500121, 108, 1500)
     , (4500121, 109, 0)
     , (4500121, 158, 7)
     , (4500121, 159, 1)
     , (4500121, 160, 20);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500121, 11, True)
     , (4500121, 13, True)
     , (4500121, 14, True)
     , (4500121, 19, True)
     , (4500121, 22, True)
     , (4500121, 69, False)
     , (4500121, 99, True)
     , (4500121, 100, True);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500121, 5, -0.033)
     , (4500121, 12, 0.5)
     , (4500121, 13, 1.0)
     , (4500121, 14, 1.0)
     , (4500121, 15, 1.0)
     , (4500121, 16, 0.7)
     , (4500121, 17, 0.7)
     , (4500121, 18, 0.7)
     , (4500121, 19, 0.7)
     , (4500121, 165, 1);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500121, 1, 'Lightwarden Robe')
     , (4500121, 16, 'A robe for those who have left the path of the Pathwardens and begun to follow the light.');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500121, 1, 33554854)
     , (4500121, 3, 536870932)
     , (4500121, 6, 67108990)
     , (4500121, 7, 268435854)
     , (4500121, 8, 100672253)
     , (4500121, 22, 872415275);

INSERT INTO `weenie_properties_spell_book` (`object_Id`, `spell`, `probability`)
VALUES (4500121, 1485, 2) /* Impenetrability V */
     , (4500121, 1331, 2) /* Strength Self V */
     , (4500121, 1353, 2) /* Endurance Self V */
     , (4500121, 1425, 2) /* Focus Self V */
     , (4500121, 1449, 2) /* Willpower Self V */
     , (4500121, 2578, 2) /* Minor Armor */
     , (4500121, 2550, 2) /* Minor Invulnerability */;
