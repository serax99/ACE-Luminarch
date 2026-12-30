-- Luminarch: milestone rewards. For milestone 5. Covers the head as well. Protects like an average suit of loot from tier 6. See Luminarch/MILESTONE-GEAR.md
DELETE FROM `weenie` WHERE `class_Id` = 4500125;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500125, 'lum4500125-sunwardenrobe', 2, '2026-12-29 00:00:00') /* Clothing */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500125, 1, 4)
     , (4500125, 3, 39)
     , (4500125, 4, 98048)
     , (4500125, 5, 200)
     , (4500125, 9, 32513)
     , (4500125, 16, 1)
     , (4500125, 19, 0)
     , (4500125, 28, 275)
     , (4500125, 33, 1)
     , (4500125, 93, 1044)
     , (4500125, 106, 300)
     , (4500125, 107, 2500)
     , (4500125, 108, 2500)
     , (4500125, 109, 0)
     , (4500125, 158, 7)
     , (4500125, 159, 1)
     , (4500125, 160, 100);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500125, 11, True)
     , (4500125, 13, True)
     , (4500125, 14, True)
     , (4500125, 19, True)
     , (4500125, 22, True)
     , (4500125, 69, False)
     , (4500125, 99, True)
     , (4500125, 100, True);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500125, 5, -0.033)
     , (4500125, 12, 0.5)
     , (4500125, 13, 1.25)
     , (4500125, 14, 1.25)
     , (4500125, 15, 1.25)
     , (4500125, 16, 0.9)
     , (4500125, 17, 0.9)
     , (4500125, 18, 0.9)
     , (4500125, 19, 0.9)
     , (4500125, 165, 1);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500125, 1, 'Sunwarden Robe')
     , (4500125, 16, 'Black cloth with a border of red and a crown of old Empyrean make, like the sun in an eclipse. It is warm to the touch, even at night.');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500125, 1, 33554854)
     , (4500125, 3, 536870932)
     , (4500125, 6, 67108990)
     , (4500125, 7, 268437178)
     , (4500125, 8, 100673470)
     , (4500125, 22, 872415275);

INSERT INTO `weenie_properties_spell_book` (`object_Id`, `spell`, `probability`)
VALUES (4500125, 1486, 2) /* Impenetrability VI */
     , (4500125, 1332, 2) /* Strength Self VI */
     , (4500125, 1354, 2) /* Endurance Self VI */
     , (4500125, 1426, 2) /* Focus Self VI */
     , (4500125, 1450, 2) /* Willpower Self VI */
     , (4500125, 2578, 2) /* Minor Armor */
     , (4500125, 2660, 2) /* Moderate Endurance */
     , (4500125, 2938, 2) /* Moderate Invulnerability */
     , (4500125, 2811, 2) /* Moderate Magic Resistance */;
