-- Luminarch: a rare drop of all our creatures of tier 9, for slayer stones. See Luminarch/SLAYER-STONES.md. Made by creature-tools/slayer.py
DELETE FROM `weenie` WHERE `class_Id` = 4500419;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500419, 'lum4500419-astralcore', 44, '2026-12-30 00:00:00') /* CraftTool */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500419, 1, 2048)
     , (4500419, 5, 10)
     , (4500419, 11, 100)
     , (4500419, 12, 1)
     , (4500419, 13, 10)
     , (4500419, 15, 0)
     , (4500419, 16, 524296)
     , (4500419, 19, 0)
     , (4500419, 33, 1)
     , (4500419, 93, 1044)
     , (4500419, 94, 2048);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500419, 22, True)
     , (4500419, 69, False);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500419, 1, 'Astral Core')
     , (4500419, 14, 'Use this on essences to make a slayer stone of tier 9.')
     , (4500419, 16, 'It is still warm. Astral creatures of any kind may carry one. It decides how strong a slayer stone becomes.')
     , (4500419, 20, 'Astral Cores');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500419, 1, 33556926)
     , (4500419, 3, 536870932)
     , (4500419, 8, 100670492)
     , (4500419, 22, 872415275)
     , (4500419, 52, 100678655);
