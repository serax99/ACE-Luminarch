-- Luminarch: what the Incandescent Mercenary fights with. Its damage is the creature's, and nobody gets it. Made by creature-tools/gen.py
DELETE FROM `weenie` WHERE `class_Id` = 4500306;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500306, 'lum4500306-incandescentmercenarysword', 6, '2026-12-30 00:00:00') /* MeleeWeapon */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500306, 1, 1)
     , (4500306, 3, 20)
     , (4500306, 5, 450)
     , (4500306, 8, 180)
     , (4500306, 9, 1048576)
     , (4500306, 16, 1)
     , (4500306, 19, 0)
     , (4500306, 33, 1)
     , (4500306, 44, 2830)
     , (4500306, 45, 3)
     , (4500306, 46, 2)
     , (4500306, 47, 6)
     , (4500306, 48, 44)
     , (4500306, 49, 40)
     , (4500306, 51, 1)
     , (4500306, 93, 1044)
     , (4500306, 114, 1);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500306, 21, 0.95)
     , (4500306, 22, 0.4)
     , (4500306, 29, 1)
     , (4500306, 39, 1.1)
     , (4500306, 62, 1)
     , (4500306, 63, 1);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500306, 1, 'Incandescent Mercenary''s Sword');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500306, 1, 33554533)
     , (4500306, 3, 536870932)
     , (4500306, 6, 67111919)
     , (4500306, 7, 268435769)
     , (4500306, 8, 100669025)
     , (4500306, 22, 872415275);
