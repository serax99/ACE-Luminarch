-- Luminarch: a slayer stone of tier 9. Property 138 is how many times the damage it does. See Luminarch/SLAYER-STONES.md. Made by creature-tools/slayer.py
DELETE FROM `weenie` WHERE `class_Id` = 4500595;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500595, 'lum4500595-astralbanderlingslayerstone', 44, '2026-12-30 00:00:00') /* CraftTool */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500595, 1, 2048)
     , (4500595, 5, 50)
     , (4500595, 16, 524296)
     , (4500595, 19, 0)
     , (4500595, 33, 1)
     , (4500595, 93, 1044)
     , (4500595, 94, 33025)
     , (4500595, 166, 2);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500595, 22, True)
     , (4500595, 69, False);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500595, 138, 1.75);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500595, 1, 'Astral Banderling Slayer Stone')
     , (4500595, 14, 'Use this stone on a melee weapon, a missile launcher or a caster in your pack.')
     , (4500595, 16, 'A weapon with this stone does 1.75 times the damage to Banderling creatures. A weapon can have one slayer stone. A stronger one takes the place of a weaker one.');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500595, 1, 33556926)
     , (4500595, 3, 536870932)
     , (4500595, 8, 100670068)
     , (4500595, 22, 872415275)
     , (4500595, 52, 100678655);
