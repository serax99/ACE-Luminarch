-- Luminarch: what the Blazing Mercenary fights with. Its damage is the creature's, and nobody gets it. Made by creature-tools/gen.py
DELETE FROM `weenie` WHERE `class_Id` = 4500304;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500304, 'lum4500304-blazingmercenarysword', 6, '2026-12-30 00:00:00') /* MeleeWeapon */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500304, 1, 1)
     , (4500304, 3, 20)
     , (4500304, 5, 450)
     , (4500304, 8, 180)
     , (4500304, 9, 1048576)
     , (4500304, 16, 1)
     , (4500304, 19, 0)
     , (4500304, 33, 1)
     , (4500304, 44, 2918)
     , (4500304, 45, 3)
     , (4500304, 46, 2)
     , (4500304, 47, 6)
     , (4500304, 48, 44)
     , (4500304, 49, 40)
     , (4500304, 51, 1)
     , (4500304, 93, 1044)
     , (4500304, 114, 1);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500304, 21, 0.95)
     , (4500304, 22, 0.4)
     , (4500304, 29, 1)
     , (4500304, 39, 1.1)
     , (4500304, 62, 1)
     , (4500304, 63, 1);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500304, 1, 'Blazing Mercenary''s Sword');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500304, 1, 33554533)
     , (4500304, 3, 536870932)
     , (4500304, 6, 67111919)
     , (4500304, 7, 268435769)
     , (4500304, 8, 100669025)
     , (4500304, 22, 872415275);
