-- Luminarch: a slayer stone of tier 5. Property 138 is how many times the damage it does. See Luminarch/SLAYER-STONES.md. Made by creature-tools/slayer.py
DELETE FROM `weenie` WHERE `class_Id` = 4500556;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500556, 'lum4500556-searingmosswartslayerstone', 44, '2026-12-30 00:00:00') /* CraftTool */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500556, 1, 2048)
     , (4500556, 5, 50)
     , (4500556, 16, 524296)
     , (4500556, 19, 0)
     , (4500556, 33, 1)
     , (4500556, 93, 1044)
     , (4500556, 94, 33025)
     , (4500556, 166, 4);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500556, 22, True)
     , (4500556, 69, False);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500556, 138, 1.45);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500556, 1, 'Searing Mosswart Slayer Stone')
     , (4500556, 14, 'Use this stone on a melee weapon, a missile launcher or a caster in your pack.')
     , (4500556, 16, 'A weapon with this stone does 1.45 times the damage to Mosswart creatures. A weapon can have one slayer stone. A stronger one takes the place of a weaker one.');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500556, 1, 33556926)
     , (4500556, 3, 536870932)
     , (4500556, 8, 100671031)
     , (4500556, 22, 872415275)
     , (4500556, 52, 100667850);
