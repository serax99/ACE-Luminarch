-- Luminarch: what bosses give, for slayer stones. See Luminarch/SLAYER-STONES.md. Made by creature-tools/slayer.py
DELETE FROM `weenie` WHERE `class_Id` = 4500404;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500404, 'lum4500404-drudgeessence', 44, '2026-12-30 00:00:00') /* CraftTool */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500404, 1, 2048)
     , (4500404, 5, 10)
     , (4500404, 11, 100)
     , (4500404, 12, 1)
     , (4500404, 13, 10)
     , (4500404, 15, 0)
     , (4500404, 16, 524296)
     , (4500404, 19, 0)
     , (4500404, 33, 1)
     , (4500404, 93, 1044)
     , (4500404, 94, 2048);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500404, 22, True)
     , (4500404, 69, False);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500404, 1, 'Drudge Essence')
     , (4500404, 14, 'Use this on a core to make a Drudge slayer stone.')
     , (4500404, 16, 'The strength of a Drudge lord, caught in the moment of defeat. A slayer stone takes as many as its tier.')
     , (4500404, 20, 'Drudge Essences');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500404, 1, 33556926)
     , (4500404, 3, 536870932)
     , (4500404, 8, 100670040)
     , (4500404, 22, 872415275);
