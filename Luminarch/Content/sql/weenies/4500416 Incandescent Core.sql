-- Luminarch: a rare drop of all our creatures of tier 6, for slayer stones. See Luminarch/SLAYER-STONES.md. Made by creature-tools/slayer.py
DELETE FROM `weenie` WHERE `class_Id` = 4500416;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500416, 'lum4500416-incandescentcore', 44, '2026-12-30 00:00:00') /* CraftTool */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500416, 1, 2048)
     , (4500416, 5, 10)
     , (4500416, 11, 100)
     , (4500416, 12, 1)
     , (4500416, 13, 10)
     , (4500416, 15, 0)
     , (4500416, 16, 524296)
     , (4500416, 19, 0)
     , (4500416, 33, 1)
     , (4500416, 93, 1044)
     , (4500416, 94, 2048);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500416, 22, True)
     , (4500416, 69, False);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500416, 1, 'Incandescent Core')
     , (4500416, 14, 'Use this on essences to make a slayer stone of tier 6.')
     , (4500416, 16, 'It is still warm. Incandescent creatures of any kind may carry one. It decides how strong a slayer stone becomes.')
     , (4500416, 20, 'Incandescent Cores');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500416, 1, 33556926)
     , (4500416, 3, 536870932)
     , (4500416, 8, 100670495)
     , (4500416, 22, 872415275)
     , (4500416, 52, 100670253);
