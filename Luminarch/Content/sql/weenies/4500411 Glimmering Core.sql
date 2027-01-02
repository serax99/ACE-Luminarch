-- Luminarch: a rare drop of all our creatures of tier 1, for slayer stones. See Luminarch/SLAYER-STONES.md. Made by creature-tools/slayer.py
DELETE FROM `weenie` WHERE `class_Id` = 4500411;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500411, 'lum4500411-glimmeringcore', 44, '2026-12-30 00:00:00') /* CraftTool */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500411, 1, 2048)
     , (4500411, 5, 10)
     , (4500411, 11, 100)
     , (4500411, 12, 1)
     , (4500411, 13, 10)
     , (4500411, 15, 0)
     , (4500411, 16, 524296)
     , (4500411, 19, 0)
     , (4500411, 33, 1)
     , (4500411, 93, 1044)
     , (4500411, 94, 2048);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500411, 22, True)
     , (4500411, 69, False);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500411, 1, 'Glimmering Core')
     , (4500411, 14, 'Use this on essences to make a slayer stone of tier 1.')
     , (4500411, 16, 'It is still warm. Glimmering creatures of any kind may carry one. It decides how strong a slayer stone becomes.')
     , (4500411, 20, 'Glimmering Cores');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500411, 1, 33556926)
     , (4500411, 3, 536870932)
     , (4500411, 8, 100670492)
     , (4500411, 22, 872415275)
     , (4500411, 52, 100670255);
