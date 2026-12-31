-- Luminarch: what bosses give, for slayer stones. See Luminarch/SLAYER-STONES.md. Made by creature-tools/slayer.py
DELETE FROM `weenie` WHERE `class_Id` = 4500403;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500403, 'lum4500403-virindiessence', 44, '2026-12-30 00:00:00') /* CraftTool */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500403, 1, 2048)
     , (4500403, 5, 10)
     , (4500403, 11, 100)
     , (4500403, 12, 1)
     , (4500403, 13, 10)
     , (4500403, 15, 0)
     , (4500403, 16, 524296)
     , (4500403, 19, 0)
     , (4500403, 33, 1)
     , (4500403, 93, 1044)
     , (4500403, 94, 2048);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500403, 22, True)
     , (4500403, 69, False);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500403, 1, 'Virindi Essence')
     , (4500403, 14, 'Use this on a core to make a Virindi slayer stone.')
     , (4500403, 16, 'The strength of a Virindi lord, caught in the moment of defeat. A slayer stone takes as many as its tier.')
     , (4500403, 20, 'Virindi Essences');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500403, 1, 33556926)
     , (4500403, 3, 536870932)
     , (4500403, 8, 100671028)
     , (4500403, 22, 872415275);
