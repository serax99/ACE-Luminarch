-- Luminarch: a slayer stone of tier 6. Property 138 is how many times the damage it does. See Luminarch/SLAYER-STONES.md. Made by creature-tools/slayer.py
DELETE FROM `weenie` WHERE `class_Id` = 4500564;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500564, 'lum4500564-incandescentdrudgeslayerstone', 44, '2026-12-30 00:00:00') /* CraftTool */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500564, 1, 2048)
     , (4500564, 5, 50)
     , (4500564, 16, 524296)
     , (4500564, 19, 0)
     , (4500564, 33, 1)
     , (4500564, 93, 1044)
     , (4500564, 94, 33025)
     , (4500564, 166, 3);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500564, 22, True)
     , (4500564, 69, False);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500564, 138, 1.55);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500564, 1, 'Incandescent Drudge Slayer Stone')
     , (4500564, 14, 'Use this stone on a melee weapon, a missile launcher or a caster in your pack.')
     , (4500564, 16, 'A weapon with this stone does 1.55 times the damage to Drudge creatures. A weapon can have one slayer stone. A stronger one takes the place of a weaker one.');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500564, 1, 33556926)
     , (4500564, 3, 536870932)
     , (4500564, 8, 100670040)
     , (4500564, 22, 872415275)
     , (4500564, 52, 100670253);
