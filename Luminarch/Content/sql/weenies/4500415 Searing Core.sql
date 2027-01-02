-- Luminarch: a rare drop of all our creatures of tier 5, for slayer stones. See Luminarch/SLAYER-STONES.md. Made by creature-tools/slayer.py
DELETE FROM `weenie` WHERE `class_Id` = 4500415;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500415, 'lum4500415-searingcore', 44, '2026-12-30 00:00:00') /* CraftTool */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500415, 1, 2048)
     , (4500415, 5, 10)
     , (4500415, 11, 100)
     , (4500415, 12, 1)
     , (4500415, 13, 10)
     , (4500415, 15, 0)
     , (4500415, 16, 524296)
     , (4500415, 19, 0)
     , (4500415, 33, 1)
     , (4500415, 93, 1044)
     , (4500415, 94, 2048);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500415, 22, True)
     , (4500415, 69, False);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500415, 1, 'Searing Core')
     , (4500415, 14, 'Use this on essences to make a slayer stone of tier 5.')
     , (4500415, 16, 'It is still warm. Searing creatures of any kind may carry one. It decides how strong a slayer stone becomes.')
     , (4500415, 20, 'Searing Cores');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500415, 1, 33556926)
     , (4500415, 3, 536870932)
     , (4500415, 8, 100670396)
     , (4500415, 22, 872415275)
     , (4500415, 52, 100667850);
