-- Luminarch: a slayer stone of tier 10. Property 138 is how many times the damage it does. See Luminarch/SLAYER-STONES.md. Made by creature-tools/slayer.py
DELETE FROM `weenie` WHERE `class_Id` = 4500604;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500604, 'lum4500604-resplendentdrudgeslayerstone', 44, '2026-12-30 00:00:00') /* CraftTool */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500604, 1, 2048)
     , (4500604, 5, 50)
     , (4500604, 16, 524296)
     , (4500604, 19, 0)
     , (4500604, 33, 1)
     , (4500604, 93, 1044)
     , (4500604, 94, 33025)
     , (4500604, 166, 3);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500604, 22, True)
     , (4500604, 69, False);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500604, 138, 1.85);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500604, 1, 'Resplendent Drudge Slayer Stone')
     , (4500604, 14, 'Use this stone on a melee weapon, a missile launcher or a caster in your pack.')
     , (4500604, 16, 'A weapon with this stone does 1.85 times the damage to Drudge creatures. A weapon can have one slayer stone. A stronger one takes the place of a weaker one.');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500604, 1, 33556926)
     , (4500604, 3, 536870932)
     , (4500604, 8, 100670040)
     , (4500604, 22, 872415275)
     , (4500604, 52, 100670214);
