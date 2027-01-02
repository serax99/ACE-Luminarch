-- Luminarch: a slayer stone of tier 1. Property 138 is how many times the damage it does. See Luminarch/SLAYER-STONES.md. Made by creature-tools/slayer.py
DELETE FROM `weenie` WHERE `class_Id` = 4500516;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500516, 'lum4500516-glimmeringmosswartslayerstone', 44, '2026-12-30 00:00:00') /* CraftTool */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500516, 1, 2048)
     , (4500516, 5, 50)
     , (4500516, 16, 524296)
     , (4500516, 19, 0)
     , (4500516, 33, 1)
     , (4500516, 93, 1044)
     , (4500516, 94, 33025)
     , (4500516, 166, 4);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500516, 22, True)
     , (4500516, 69, False);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500516, 138, 1.2);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500516, 1, 'Glimmering Mosswart Slayer Stone')
     , (4500516, 14, 'Use this stone on a melee weapon, a missile launcher or a caster in your pack.')
     , (4500516, 16, 'A weapon with this stone does 1.2 times the damage to Mosswart creatures. A weapon can have one slayer stone. A stronger one takes the place of a weaker one.');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500516, 1, 33556926)
     , (4500516, 3, 536870932)
     , (4500516, 8, 100671031)
     , (4500516, 22, 872415275)
     , (4500516, 52, 100670255);
