-- Luminarch: a rare drop of all our creatures of tier 7, for slayer stones. See Luminarch/SLAYER-STONES.md. Made by creature-tools/slayer.py
DELETE FROM `weenie` WHERE `class_Id` = 4500417;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500417, 'lum4500417-sunforgedcore', 44, '2026-12-30 00:00:00') /* CraftTool */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500417, 1, 2048)
     , (4500417, 5, 10)
     , (4500417, 11, 100)
     , (4500417, 12, 1)
     , (4500417, 13, 10)
     , (4500417, 15, 0)
     , (4500417, 16, 524296)
     , (4500417, 19, 0)
     , (4500417, 33, 1)
     , (4500417, 93, 1044)
     , (4500417, 94, 2048);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500417, 22, True)
     , (4500417, 69, False);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500417, 1, 'Sunforged Core')
     , (4500417, 14, 'Use this on essences to make a slayer stone of tier 7.')
     , (4500417, 16, 'It is still warm. Sunforged creatures of any kind may carry one. It decides how strong a slayer stone becomes.')
     , (4500417, 20, 'Sunforged Cores');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500417, 1, 33556926)
     , (4500417, 3, 536870932)
     , (4500417, 8, 100670489)
     , (4500417, 22, 872415275)
     , (4500417, 52, 100670254);
