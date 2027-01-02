-- Luminarch: a slayer stone of tier 6. Property 138 is how many times the damage it does. See Luminarch/SLAYER-STONES.md. Made by creature-tools/slayer.py
DELETE FROM `weenie` WHERE `class_Id` = 4500562;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500562, 'lum4500562-incandescenttuskerslayerstone', 44, '2026-12-30 00:00:00') /* CraftTool */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500562, 1, 2048)
     , (4500562, 5, 50)
     , (4500562, 16, 524296)
     , (4500562, 19, 0)
     , (4500562, 33, 1)
     , (4500562, 93, 1044)
     , (4500562, 94, 33025)
     , (4500562, 166, 8);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500562, 22, True)
     , (4500562, 69, False);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500562, 138, 1.55);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500562, 1, 'Incandescent Tusker Slayer Stone')
     , (4500562, 14, 'Use this stone on a melee weapon, a missile launcher or a caster in your pack.')
     , (4500562, 16, 'A weapon with this stone does 1.55 times the damage to Tusker creatures. A weapon can have one slayer stone. A stronger one takes the place of a weaker one.');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500562, 1, 33556926)
     , (4500562, 3, 536870932)
     , (4500562, 8, 100671033)
     , (4500562, 22, 872415275)
     , (4500562, 52, 100670253);
