-- Luminarch: a slayer stone of tier 7. Property 138 is how many times the damage it does. See Luminarch/SLAYER-STONES.md. Made by creature-tools/slayer.py
DELETE FROM `weenie` WHERE `class_Id` = 4500577;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500577, 'lum4500577-sunforgedsclavusslayerstone', 44, '2026-12-30 00:00:00') /* CraftTool */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500577, 1, 2048)
     , (4500577, 5, 50)
     , (4500577, 16, 524296)
     , (4500577, 19, 0)
     , (4500577, 33, 1)
     , (4500577, 93, 1044)
     , (4500577, 94, 33025)
     , (4500577, 166, 26);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500577, 22, True)
     , (4500577, 69, False);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500577, 138, 1.6);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500577, 1, 'Sunforged Sclavus Slayer Stone')
     , (4500577, 14, 'Use this stone on a melee weapon, a missile launcher or a caster in your pack.')
     , (4500577, 16, 'A weapon with this stone does 1.6 times the damage to Sclavus creatures. A weapon can have one slayer stone. A stronger one takes the place of a weaker one.');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500577, 1, 33556926)
     , (4500577, 3, 536870932)
     , (4500577, 8, 100672169)
     , (4500577, 22, 872415275)
     , (4500577, 52, 100670254);
