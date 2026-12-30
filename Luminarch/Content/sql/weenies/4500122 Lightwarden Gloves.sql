-- Luminarch: milestone rewards. For milestone 1, with the Lightwarden Robe. See Luminarch/MILESTONE-GEAR.md
DELETE FROM `weenie` WHERE `class_Id` = 4500122;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500122, 'lum4500122-lightwardengloves', 2, '2026-12-29 00:00:00') /* Clothing */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500122, 1, 2)
     , (4500122, 3, 84)
     , (4500122, 4, 32768)
     , (4500122, 5, 100)
     , (4500122, 9, 32)
     , (4500122, 16, 1)
     , (4500122, 19, 0)
     , (4500122, 28, 230)
     , (4500122, 33, 1)
     , (4500122, 93, 1044)
     , (4500122, 106, 200)
     , (4500122, 107, 1500)
     , (4500122, 108, 1500)
     , (4500122, 109, 0)
     , (4500122, 158, 7)
     , (4500122, 159, 1)
     , (4500122, 160, 20);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500122, 11, True)
     , (4500122, 13, True)
     , (4500122, 14, True)
     , (4500122, 19, True)
     , (4500122, 22, True)
     , (4500122, 69, False)
     , (4500122, 99, True)
     , (4500122, 100, True);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500122, 5, -0.033)
     , (4500122, 12, 0.5)
     , (4500122, 13, 1.0)
     , (4500122, 14, 1.0)
     , (4500122, 15, 1.0)
     , (4500122, 16, 0.7)
     , (4500122, 17, 0.7)
     , (4500122, 18, 0.7)
     , (4500122, 19, 0.7)
     , (4500122, 165, 1);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500122, 1, 'Lightwarden Gloves')
     , (4500122, 16, 'Gloves for those who have left the path of the Pathwardens and begun to follow the light.');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500122, 1, 33554648)
     , (4500122, 3, 536870932)
     , (4500122, 6, 67108990)
     , (4500122, 7, 268435464)
     , (4500122, 8, 100669139)
     , (4500122, 22, 872415275);

INSERT INTO `weenie_properties_spell_book` (`object_Id`, `spell`, `probability`)
VALUES (4500122, 1485, 2) /* Impenetrability V */
     , (4500122, 1377, 2) /* Coordination Self V */
     , (4500122, 1401, 2) /* Quickness Self V */
     , (4500122, 2628, 2) /* Minor Stamina Gain */;
