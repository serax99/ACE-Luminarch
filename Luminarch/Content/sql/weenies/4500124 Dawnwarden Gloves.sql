-- Luminarch: milestone rewards. For milestone 3, with the Dawnwarden Robe. See Luminarch/MILESTONE-GEAR.md
DELETE FROM `weenie` WHERE `class_Id` = 4500124;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500124, 'lum4500124-dawnwardengloves', 2, '2026-12-29 00:00:00') /* Clothing */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500124, 1, 2)
     , (4500124, 3, 21)
     , (4500124, 4, 32768)
     , (4500124, 5, 100)
     , (4500124, 9, 32)
     , (4500124, 16, 1)
     , (4500124, 19, 0)
     , (4500124, 28, 270)
     , (4500124, 33, 1)
     , (4500124, 93, 1044)
     , (4500124, 106, 250)
     , (4500124, 107, 2000)
     , (4500124, 108, 2000)
     , (4500124, 109, 0)
     , (4500124, 158, 7)
     , (4500124, 159, 1)
     , (4500124, 160, 50);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500124, 11, True)
     , (4500124, 13, True)
     , (4500124, 14, True)
     , (4500124, 19, True)
     , (4500124, 22, True)
     , (4500124, 69, False)
     , (4500124, 99, True)
     , (4500124, 100, True);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500124, 5, -0.033)
     , (4500124, 12, 0.5)
     , (4500124, 13, 1.1)
     , (4500124, 14, 1.1)
     , (4500124, 15, 1.1)
     , (4500124, 16, 0.7)
     , (4500124, 17, 0.7)
     , (4500124, 18, 0.7)
     , (4500124, 19, 0.7)
     , (4500124, 165, 1);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500124, 1, 'Dawnwarden Gloves')
     , (4500124, 16, 'Golden gloves, like the first line of light before dawn.');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500124, 1, 33554648)
     , (4500124, 3, 536870932)
     , (4500124, 6, 67108990)
     , (4500124, 7, 268436875)
     , (4500124, 8, 100677239)
     , (4500124, 22, 872415275);

INSERT INTO `weenie_properties_spell_book` (`object_Id`, `spell`, `probability`)
VALUES (4500124, 1486, 2) /* Impenetrability VI */
     , (4500124, 1378, 2) /* Coordination Self VI */
     , (4500124, 1402, 2) /* Quickness Self VI */
     , (4500124, 2628, 2) /* Minor Stamina Gain */
     , (4500124, 2627, 2) /* Minor Mana Gain */;
