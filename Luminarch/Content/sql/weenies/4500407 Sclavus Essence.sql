-- Luminarch: what bosses give, for slayer stones. See Luminarch/SLAYER-STONES.md. Made by creature-tools/slayer.py
DELETE FROM `weenie` WHERE `class_Id` = 4500407;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500407, 'lum4500407-sclavusessence', 44, '2026-12-30 00:00:00') /* CraftTool */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500407, 1, 2048)
     , (4500407, 5, 10)
     , (4500407, 11, 100)
     , (4500407, 12, 1)
     , (4500407, 13, 10)
     , (4500407, 15, 0)
     , (4500407, 16, 524296)
     , (4500407, 19, 0)
     , (4500407, 33, 1)
     , (4500407, 93, 1044)
     , (4500407, 94, 2048);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500407, 22, True)
     , (4500407, 69, False);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500407, 1, 'Sclavus Essence')
     , (4500407, 14, 'Use this on a core to make a Sclavus slayer stone.')
     , (4500407, 16, 'The strength of a Sclavus lord, caught in the moment of defeat. A slayer stone takes as many as its tier.')
     , (4500407, 20, 'Sclavus Essences');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500407, 1, 33556926)
     , (4500407, 3, 536870932)
     , (4500407, 8, 100672169)
     , (4500407, 22, 872415275);
