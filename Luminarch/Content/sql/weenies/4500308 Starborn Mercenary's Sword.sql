-- Luminarch: what the Starborn Mercenary fights with. Its damage is the creature's, and nobody gets it. Made by creature-tools/gen.py
DELETE FROM `weenie` WHERE `class_Id` = 4500308;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500308, 'lum4500308-starbornmercenarysword', 6, '2026-12-30 00:00:00') /* MeleeWeapon */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500308, 1, 1)
     , (4500308, 3, 20)
     , (4500308, 5, 450)
     , (4500308, 8, 180)
     , (4500308, 9, 1048576)
     , (4500308, 16, 1)
     , (4500308, 19, 0)
     , (4500308, 33, 1)
     , (4500308, 44, 5298)
     , (4500308, 45, 3)
     , (4500308, 46, 2)
     , (4500308, 47, 6)
     , (4500308, 48, 44)
     , (4500308, 49, 40)
     , (4500308, 51, 1)
     , (4500308, 93, 1044)
     , (4500308, 114, 1);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500308, 21, 0.95)
     , (4500308, 22, 0.4)
     , (4500308, 29, 1)
     , (4500308, 39, 1.1)
     , (4500308, 62, 1)
     , (4500308, 63, 1);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500308, 1, 'Starborn Mercenary''s Sword');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500308, 1, 33554533)
     , (4500308, 3, 536870932)
     , (4500308, 6, 67111919)
     , (4500308, 7, 268435769)
     , (4500308, 8, 100669025)
     , (4500308, 22, 872415275);
