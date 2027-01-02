-- Luminarch: a slayer stone of tier 10. Property 138 is how many times the damage it does. See Luminarch/SLAYER-STONES.md. Made by creature-tools/slayer.py
DELETE FROM `weenie` WHERE `class_Id` = 4500601;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500601, 'lum4500601-resplendentlugianslayerstone', 44, '2026-12-30 00:00:00') /* CraftTool */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500601, 1, 2048)
     , (4500601, 5, 50)
     , (4500601, 16, 524296)
     , (4500601, 19, 0)
     , (4500601, 33, 1)
     , (4500601, 93, 1044)
     , (4500601, 94, 33025)
     , (4500601, 166, 5);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500601, 22, True)
     , (4500601, 69, False);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500601, 138, 1.85);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500601, 1, 'Resplendent Lugian Slayer Stone')
     , (4500601, 14, 'Use this stone on a melee weapon, a missile launcher or a caster in your pack.')
     , (4500601, 16, 'A weapon with this stone does 1.85 times the damage to Lugian creatures. A weapon can have one slayer stone. A stronger one takes the place of a weaker one.');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500601, 1, 33556926)
     , (4500601, 3, 536870932)
     , (4500601, 8, 100667447)
     , (4500601, 22, 872415275)
     , (4500601, 52, 100670214);
