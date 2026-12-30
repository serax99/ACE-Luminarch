-- Luminarch: milestone rewards. For milestone 3. Covers the head as well. Protects like an average suit of loot from tier 3 to 4. See Luminarch/MILESTONE-GEAR.md
DELETE FROM `weenie` WHERE `class_Id` = 4500123;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500123, 'lum4500123-dawnwardenrobe', 2, '2026-12-29 00:00:00') /* Clothing */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500123, 1, 4)
     , (4500123, 3, 2)
     , (4500123, 4, 98048)
     , (4500123, 5, 200)
     , (4500123, 9, 32513)
     , (4500123, 16, 1)
     , (4500123, 19, 0)
     , (4500123, 28, 240)
     , (4500123, 33, 1)
     , (4500123, 93, 1044)
     , (4500123, 106, 250)
     , (4500123, 107, 2000)
     , (4500123, 108, 2000)
     , (4500123, 109, 0)
     , (4500123, 158, 7)
     , (4500123, 159, 1)
     , (4500123, 160, 50);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500123, 11, True)
     , (4500123, 13, True)
     , (4500123, 14, True)
     , (4500123, 19, True)
     , (4500123, 22, True)
     , (4500123, 69, False)
     , (4500123, 99, True)
     , (4500123, 100, True);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500123, 5, -0.033)
     , (4500123, 12, 0.5)
     , (4500123, 13, 1.1)
     , (4500123, 14, 1.1)
     , (4500123, 15, 1.1)
     , (4500123, 16, 0.7)
     , (4500123, 17, 0.7)
     , (4500123, 18, 0.7)
     , (4500123, 19, 0.7)
     , (4500123, 165, 1);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500123, 1, 'Dawnwarden Robe')
     , (4500123, 16, 'Midnight cloth with a border of gold, as the sky looks just before dawn.');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500123, 1, 33554854)
     , (4500123, 3, 536870932)
     , (4500123, 6, 67108990)
     , (4500123, 7, 268437178)
     , (4500123, 8, 100689362)
     , (4500123, 22, 872415275);

INSERT INTO `weenie_properties_spell_book` (`object_Id`, `spell`, `probability`)
VALUES (4500123, 1486, 2) /* Impenetrability VI */
     , (4500123, 1332, 2) /* Strength Self VI */
     , (4500123, 1354, 2) /* Endurance Self VI */
     , (4500123, 1426, 2) /* Focus Self VI */
     , (4500123, 1450, 2) /* Willpower Self VI */
     , (4500123, 2578, 2) /* Minor Armor */
     , (4500123, 2550, 2) /* Minor Invulnerability */
     , (4500123, 2559, 2) /* Minor Magic Resistance */
     , (4500123, 2580, 2) /* Minor Endurance */;
