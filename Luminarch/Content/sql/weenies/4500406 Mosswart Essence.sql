-- Luminarch: what bosses give, for slayer stones. See Luminarch/SLAYER-STONES.md. Made by creature-tools/slayer.py
DELETE FROM `weenie` WHERE `class_Id` = 4500406;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500406, 'lum4500406-mosswartessence', 44, '2026-12-30 00:00:00') /* CraftTool */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500406, 1, 2048)
     , (4500406, 5, 10)
     , (4500406, 11, 100)
     , (4500406, 12, 1)
     , (4500406, 13, 10)
     , (4500406, 15, 0)
     , (4500406, 16, 524296)
     , (4500406, 19, 0)
     , (4500406, 33, 1)
     , (4500406, 93, 1044)
     , (4500406, 94, 2048);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500406, 22, True)
     , (4500406, 69, False);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500406, 1, 'Mosswart Essence')
     , (4500406, 14, 'Use this on a core to make a Mosswart slayer stone.')
     , (4500406, 16, 'The strength of a Mosswart lord, caught in the moment of defeat. A slayer stone takes as many as its tier.')
     , (4500406, 20, 'Mosswart Essences');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500406, 1, 33556926)
     , (4500406, 3, 536870932)
     , (4500406, 8, 100671031)
     , (4500406, 22, 872415275);
