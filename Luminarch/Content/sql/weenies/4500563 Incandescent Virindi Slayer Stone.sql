-- Luminarch: a slayer stone of tier 6. Property 138 is how many times the damage it does. See Luminarch/SLAYER-STONES.md. Made by creature-tools/slayer.py
DELETE FROM `weenie` WHERE `class_Id` = 4500563;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500563, 'lum4500563-incandescentvirindislayerstone', 44, '2026-12-30 00:00:00') /* CraftTool */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500563, 1, 2048)
     , (4500563, 5, 50)
     , (4500563, 16, 524296)
     , (4500563, 19, 0)
     , (4500563, 33, 1)
     , (4500563, 93, 1044)
     , (4500563, 94, 33025)
     , (4500563, 166, 19);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500563, 22, True)
     , (4500563, 69, False);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500563, 138, 1.55);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500563, 1, 'Incandescent Virindi Slayer Stone')
     , (4500563, 14, 'Use this stone on a melee weapon, a missile launcher or a caster in your pack.')
     , (4500563, 16, 'A weapon with this stone does 1.55 times the damage to Virindi creatures. A weapon can have one slayer stone. A stronger one takes the place of a weaker one.');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500563, 1, 33556926)
     , (4500563, 3, 536870932)
     , (4500563, 8, 100671028)
     , (4500563, 22, 872415275)
     , (4500563, 52, 100670253);
