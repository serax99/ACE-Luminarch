-- Luminarch: a slayer stone of tier 3. Property 138 is how many times the damage it does. See Luminarch/SLAYER-STONES.md. Made by creature-tools/slayer.py
DELETE FROM `weenie` WHERE `class_Id` = 4500537;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500537, 'lum4500537-gleamingsclavusslayerstone', 44, '2026-12-30 00:00:00') /* CraftTool */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500537, 1, 2048)
     , (4500537, 5, 50)
     , (4500537, 16, 524296)
     , (4500537, 19, 0)
     , (4500537, 33, 1)
     , (4500537, 93, 1044)
     , (4500537, 94, 33025)
     , (4500537, 166, 26);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500537, 22, True)
     , (4500537, 69, False);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500537, 138, 1.3);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500537, 1, 'Gleaming Sclavus Slayer Stone')
     , (4500537, 14, 'Use this stone on a melee weapon, a missile launcher or a caster in your pack.')
     , (4500537, 16, 'A weapon with this stone does 1.3 times the damage to Sclavus creatures. A weapon can have one slayer stone. A stronger one takes the place of a weaker one.');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500537, 1, 33556926)
     , (4500537, 3, 536870932)
     , (4500537, 8, 100672169)
     , (4500537, 22, 872415275)
     , (4500537, 52, 100670252);
