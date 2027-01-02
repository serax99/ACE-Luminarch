-- Luminarch: a slayer stone of tier 4. Property 138 is how many times the damage it does. See Luminarch/SLAYER-STONES.md. Made by creature-tools/slayer.py
DELETE FROM `weenie` WHERE `class_Id` = 4500541;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500541, 'lum4500541-blazinglugianslayerstone', 44, '2026-12-30 00:00:00') /* CraftTool */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500541, 1, 2048)
     , (4500541, 5, 50)
     , (4500541, 16, 524296)
     , (4500541, 19, 0)
     , (4500541, 33, 1)
     , (4500541, 93, 1044)
     , (4500541, 94, 33025)
     , (4500541, 166, 5);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500541, 22, True)
     , (4500541, 69, False);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500541, 138, 1.4);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500541, 1, 'Blazing Lugian Slayer Stone')
     , (4500541, 14, 'Use this stone on a melee weapon, a missile launcher or a caster in your pack.')
     , (4500541, 16, 'A weapon with this stone does 1.4 times the damage to Lugian creatures. A weapon can have one slayer stone. A stronger one takes the place of a weaker one.');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500541, 1, 33556926)
     , (4500541, 3, 536870932)
     , (4500541, 8, 100667447)
     , (4500541, 22, 872415275)
     , (4500541, 52, 100667891);
