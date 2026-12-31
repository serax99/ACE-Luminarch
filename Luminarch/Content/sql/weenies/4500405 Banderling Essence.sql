-- Luminarch: what bosses give, for slayer stones. See Luminarch/SLAYER-STONES.md. Made by creature-tools/slayer.py
DELETE FROM `weenie` WHERE `class_Id` = 4500405;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500405, 'lum4500405-banderlingessence', 44, '2026-12-30 00:00:00') /* CraftTool */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500405, 1, 2048)
     , (4500405, 5, 10)
     , (4500405, 11, 100)
     , (4500405, 12, 1)
     , (4500405, 13, 10)
     , (4500405, 15, 0)
     , (4500405, 16, 524296)
     , (4500405, 19, 0)
     , (4500405, 33, 1)
     , (4500405, 93, 1044)
     , (4500405, 94, 2048);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500405, 22, True)
     , (4500405, 69, False);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500405, 1, 'Banderling Essence')
     , (4500405, 14, 'Use this on a core to make a Banderling slayer stone.')
     , (4500405, 16, 'The strength of a Banderling lord, caught in the moment of defeat. A slayer stone takes as many as its tier.')
     , (4500405, 20, 'Banderling Essences');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500405, 1, 33556926)
     , (4500405, 3, 536870932)
     , (4500405, 8, 100670068)
     , (4500405, 22, 872415275);
