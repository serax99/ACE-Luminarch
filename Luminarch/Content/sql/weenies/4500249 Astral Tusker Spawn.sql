-- Luminarch: a random spawn of tier 9: Astral Tusker, or one of the four others of its kind and tier. Made by creature-tools/overworld.py
DELETE FROM `weenie` WHERE `class_Id` = 4500249;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500249, 'lum4500249-astraltuskerspawn', 1, '2026-12-30 00:00:00') /* Generic */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500249, 81, 1)
     , (4500249, 82, 1)
     , (4500249, 93, 1044);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500249, 1, True)
     , (4500249, 11, True)
     , (4500249, 18, True);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500249, 41, 600)
     , (4500249, 43, 5);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500249, 1, 'Astral Tusker Spawn');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500249, 1, 33555051)
     , (4500249, 8, 100667494);

INSERT INTO `weenie_properties_generator` (`object_Id`, `probability`, `weenie_Class_Id`, `delay`, `init_Create`, `max_Create`, `when_Create`, `where_Create`, `stack_Size`, `palette_Id`, `shade`, `obj_Cell_Id`, `origin_X`, `origin_Y`, `origin_Z`, `angles_W`, `angles_X`, `angles_Y`, `angles_Z`)
VALUES (4500249, 0.4, 4501094, 600, 1, 1, 1, 2, -1, 0, 0, 0, 0, 0, 0, 1, 0, 0, 0/* Astral Tusker */)
     , (4500249, 0.7, 4501096, 600, 1, 1, 1, 2, -1, 0, 0, 0, 0, 0, 0, 1, 0, 0, 0/* Astral Devastator */)
     , (4500249, 0.82, 4501097, 600, 1, 1, 1, 2, -1, 0, 0, 0, 0, 0, 0, 1, 0, 0, 0/* Astral Chittick */)
     , (4500249, 0.91, 4501098, 600, 1, 1, 1, 2, -1, 0, 0, 0, 0, 0, 0, 1, 0, 0, 0/* Astral Reaper */)
     , (4500249, 1.0, 4501099, 600, 1, 1, 1, 2, -1, 0, 0, 0, 0, 0, 0, 1, 0, 0, 0/* Astral Sycophant */);
