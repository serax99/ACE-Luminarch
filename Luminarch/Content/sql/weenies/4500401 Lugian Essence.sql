-- Luminarch: what bosses give, for slayer stones. See Luminarch/SLAYER-STONES.md. Made by creature-tools/citadel.py
DELETE FROM `weenie` WHERE `class_Id` = 4500401;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500401, 'lum4500401-lugianessence', 44, '2026-12-30 00:00:00') /* CraftTool */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500401, 1, 2048)
     , (4500401, 5, 10)
     , (4500401, 11, 100)
     , (4500401, 12, 1)
     , (4500401, 13, 10)
     , (4500401, 15, 0)
     , (4500401, 16, 524296)
     , (4500401, 19, 0)
     , (4500401, 33, 1)
     , (4500401, 93, 1044)
     , (4500401, 94, 2048);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500401, 22, True)
     , (4500401, 69, False);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500401, 1, 'Lugian Essence')
     , (4500401, 14, 'Use this on a core to make a Lugian slayer stone.')
     , (4500401, 16, 'The strength of a Lugian lord, caught in the moment of defeat. A slayer stone takes as many as its tier.')
     , (4500401, 20, 'Lugian Essences');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500401, 1, 33556926)
     , (4500401, 3, 536870932)
     , (4500401, 8, 100671512)
     , (4500401, 22, 872415275);
