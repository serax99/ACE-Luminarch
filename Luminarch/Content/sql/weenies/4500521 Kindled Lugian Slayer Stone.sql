-- Luminarch: a slayer stone of tier 2. Property 138 is how many times the damage it does. See Luminarch/SLAYER-STONES.md. Made by creature-tools/slayer.py
DELETE FROM `weenie` WHERE `class_Id` = 4500521;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500521, 'lum4500521-kindledlugianslayerstone', 44, '2026-12-30 00:00:00') /* CraftTool */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500521, 1, 2048)
     , (4500521, 5, 50)
     , (4500521, 16, 524296)
     , (4500521, 19, 0)
     , (4500521, 33, 1)
     , (4500521, 93, 1044)
     , (4500521, 94, 33025)
     , (4500521, 166, 5);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500521, 22, True)
     , (4500521, 69, False);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500521, 138, 1.25);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500521, 1, 'Kindled Lugian Slayer Stone')
     , (4500521, 14, 'Use this stone on a melee weapon, a missile launcher or a caster in your pack.')
     , (4500521, 16, 'A weapon with this stone does 1.25 times the damage to Lugian creatures. A weapon can have one slayer stone. A stronger one takes the place of a weaker one.');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500521, 1, 33556926)
     , (4500521, 3, 536870932)
     , (4500521, 8, 100667447)
     , (4500521, 22, 872415275)
     , (4500521, 52, 100667860);
