-- Luminarch: a rare drop of all our creatures of tier 10, for slayer stones. See Luminarch/SLAYER-STONES.md. Made by creature-tools/slayer.py
DELETE FROM `weenie` WHERE `class_Id` = 4500420;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500420, 'lum4500420-resplendentcore', 44, '2026-12-30 00:00:00') /* CraftTool */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500420, 1, 2048)
     , (4500420, 5, 10)
     , (4500420, 11, 100)
     , (4500420, 12, 1)
     , (4500420, 13, 10)
     , (4500420, 15, 0)
     , (4500420, 16, 524296)
     , (4500420, 19, 0)
     , (4500420, 33, 1)
     , (4500420, 93, 1044)
     , (4500420, 94, 2048);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500420, 22, True)
     , (4500420, 69, False);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500420, 1, 'Resplendent Core')
     , (4500420, 14, 'Use this on essences to make a slayer stone of tier 10.')
     , (4500420, 16, 'It is still warm. Resplendent creatures of any kind may carry one. It decides how strong a slayer stone becomes.')
     , (4500420, 20, 'Resplendent Cores');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500420, 1, 33556926)
     , (4500420, 3, 536870932)
     , (4500420, 8, 100670489)
     , (4500420, 22, 872415275)
     , (4500420, 52, 100670214);
