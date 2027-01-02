-- Luminarch: a slayer stone of tier 2. Property 138 is how many times the damage it does. See Luminarch/SLAYER-STONES.md. Made by creature-tools/slayer.py
DELETE FROM `weenie` WHERE `class_Id` = 4500522;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500522, 'lum4500522-kindledtuskerslayerstone', 44, '2026-12-30 00:00:00') /* CraftTool */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500522, 1, 2048)
     , (4500522, 5, 50)
     , (4500522, 16, 524296)
     , (4500522, 19, 0)
     , (4500522, 33, 1)
     , (4500522, 93, 1044)
     , (4500522, 94, 33025)
     , (4500522, 166, 8);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500522, 22, True)
     , (4500522, 69, False);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500522, 138, 1.25);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500522, 1, 'Kindled Tusker Slayer Stone')
     , (4500522, 14, 'Use this stone on a melee weapon, a missile launcher or a caster in your pack.')
     , (4500522, 16, 'A weapon with this stone does 1.25 times the damage to Tusker creatures. A weapon can have one slayer stone. A stronger one takes the place of a weaker one.');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500522, 1, 33556926)
     , (4500522, 3, 536870932)
     , (4500522, 8, 100671033)
     , (4500522, 22, 872415275)
     , (4500522, 52, 100667860);
