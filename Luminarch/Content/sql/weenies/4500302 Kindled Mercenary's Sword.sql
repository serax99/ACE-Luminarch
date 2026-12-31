-- Luminarch: what the Kindled Mercenary fights with. Its damage is the creature's, and nobody gets it. Made by creature-tools/gen.py
DELETE FROM `weenie` WHERE `class_Id` = 4500302;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500302, 'lum4500302-kindledmercenarysword', 6, '2026-12-30 00:00:00') /* MeleeWeapon */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500302, 1, 1)
     , (4500302, 3, 20)
     , (4500302, 5, 450)
     , (4500302, 8, 180)
     , (4500302, 9, 1048576)
     , (4500302, 16, 1)
     , (4500302, 19, 0)
     , (4500302, 33, 1)
     , (4500302, 44, 2235)
     , (4500302, 45, 3)
     , (4500302, 46, 2)
     , (4500302, 47, 6)
     , (4500302, 48, 44)
     , (4500302, 49, 40)
     , (4500302, 51, 1)
     , (4500302, 93, 1044)
     , (4500302, 114, 1);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500302, 21, 0.95)
     , (4500302, 22, 0.4)
     , (4500302, 29, 1)
     , (4500302, 39, 1.1)
     , (4500302, 62, 1)
     , (4500302, 63, 1);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500302, 1, 'Kindled Mercenary''s Sword');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500302, 1, 33554533)
     , (4500302, 3, 536870932)
     , (4500302, 6, 67111919)
     , (4500302, 7, 268435769)
     , (4500302, 8, 100669025)
     , (4500302, 22, 872415275);
