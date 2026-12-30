-- Luminarch: milestone rewards. For milestone 5, with the Sunwarden Robe. See Luminarch/MILESTONE-GEAR.md
DELETE FROM `weenie` WHERE `class_Id` = 4500126;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500126, 'lum4500126-sunwardengloves', 2, '2026-12-29 00:00:00') /* Clothing */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500126, 1, 2)
     , (4500126, 3, 14)
     , (4500126, 4, 32768)
     , (4500126, 5, 100)
     , (4500126, 9, 32)
     , (4500126, 16, 1)
     , (4500126, 19, 0)
     , (4500126, 28, 295)
     , (4500126, 33, 1)
     , (4500126, 93, 1044)
     , (4500126, 106, 300)
     , (4500126, 107, 2500)
     , (4500126, 108, 2500)
     , (4500126, 109, 0)
     , (4500126, 158, 7)
     , (4500126, 159, 1)
     , (4500126, 160, 100);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500126, 11, True)
     , (4500126, 13, True)
     , (4500126, 14, True)
     , (4500126, 19, True)
     , (4500126, 22, True)
     , (4500126, 69, False)
     , (4500126, 99, True)
     , (4500126, 100, True);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500126, 5, -0.033)
     , (4500126, 12, 0.5)
     , (4500126, 13, 1.25)
     , (4500126, 14, 1.25)
     , (4500126, 15, 1.25)
     , (4500126, 16, 0.9)
     , (4500126, 17, 0.9)
     , (4500126, 18, 0.9)
     , (4500126, 19, 0.9)
     , (4500126, 165, 1);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500126, 1, 'Sunwarden Gloves')
     , (4500126, 16, 'Red gloves that hold the heat of the sun.');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500126, 1, 33554648)
     , (4500126, 3, 536870932)
     , (4500126, 6, 67108990)
     , (4500126, 7, 268435473)
     , (4500126, 8, 100669234)
     , (4500126, 22, 872415275);

INSERT INTO `weenie_properties_spell_book` (`object_Id`, `spell`, `probability`)
VALUES (4500126, 1486, 2) /* Impenetrability VI */
     , (4500126, 1378, 2) /* Coordination Self VI */
     , (4500126, 1402, 2) /* Quickness Self VI */
     , (4500126, 2625, 2) /* Major Stamina Gain */
     , (4500126, 2624, 2) /* Major Mana Gain */;
