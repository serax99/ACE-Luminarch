-- Luminarch: a slayer stone of tier 5. Property 138 is how many times the damage it does. See Luminarch/SLAYER-STONES.md. Made by creature-tools/slayer.py
DELETE FROM `weenie` WHERE `class_Id` = 4500555;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500555, 'lum4500555-searingbanderlingslayerstone', 44, '2026-12-30 00:00:00') /* CraftTool */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500555, 1, 2048)
     , (4500555, 5, 50)
     , (4500555, 16, 524296)
     , (4500555, 19, 0)
     , (4500555, 33, 1)
     , (4500555, 93, 1044)
     , (4500555, 94, 33025)
     , (4500555, 166, 2);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500555, 22, True)
     , (4500555, 69, False);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500555, 138, 1.45);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500555, 1, 'Searing Banderling Slayer Stone')
     , (4500555, 14, 'Use this stone on a melee weapon, a missile launcher or a caster in your pack.')
     , (4500555, 16, 'A weapon with this stone does 1.45 times the damage to Banderling creatures. A weapon can have one slayer stone. A stronger one takes the place of a weaker one.');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500555, 1, 33556926)
     , (4500555, 3, 536870932)
     , (4500555, 8, 100670068)
     , (4500555, 22, 872415275)
     , (4500555, 52, 100667850);
