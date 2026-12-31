-- Luminarch: what the Resplendent Mercenary fights with. Its damage is the creature's, and nobody gets it. Made by creature-tools/gen.py
DELETE FROM `weenie` WHERE `class_Id` = 4500310;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500310, 'lum4500310-resplendentmercenarysword', 6, '2026-12-30 00:00:00') /* MeleeWeapon */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500310, 1, 1)
     , (4500310, 3, 20)
     , (4500310, 5, 450)
     , (4500310, 8, 180)
     , (4500310, 9, 1048576)
     , (4500310, 16, 1)
     , (4500310, 19, 0)
     , (4500310, 33, 1)
     , (4500310, 44, 9071)
     , (4500310, 45, 3)
     , (4500310, 46, 2)
     , (4500310, 47, 6)
     , (4500310, 48, 44)
     , (4500310, 49, 40)
     , (4500310, 51, 1)
     , (4500310, 93, 1044)
     , (4500310, 114, 1);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500310, 21, 0.95)
     , (4500310, 22, 0.4)
     , (4500310, 29, 1)
     , (4500310, 39, 1.1)
     , (4500310, 62, 1)
     , (4500310, 63, 1);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500310, 1, 'Resplendent Mercenary''s Sword');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500310, 1, 33554533)
     , (4500310, 3, 536870932)
     , (4500310, 6, 67111919)
     , (4500310, 7, 268435769)
     , (4500310, 8, 100669025)
     , (4500310, 22, 872415275);
