-- Luminarch: a random spawn of tier 5: Searing Tusker, or one of the four others of its kind and tier. Made by creature-tools/overworld.py
DELETE FROM `weenie` WHERE `class_Id` = 4500245;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500245, 'lum4500245-searingtuskerspawn', 1, '2026-12-30 00:00:00') /* Generic */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500245, 81, 1)
     , (4500245, 82, 1)
     , (4500245, 93, 1044);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500245, 1, True)
     , (4500245, 11, True)
     , (4500245, 18, True);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500245, 41, 600)
     , (4500245, 43, 5);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500245, 1, 'Searing Tusker Spawn');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500245, 1, 33555051)
     , (4500245, 8, 100667494);

INSERT INTO `weenie_properties_generator` (`object_Id`, `probability`, `weenie_Class_Id`, `delay`, `init_Create`, `max_Create`, `when_Create`, `where_Create`, `stack_Size`, `palette_Id`, `shade`, `obj_Cell_Id`, `origin_X`, `origin_Y`, `origin_Z`, `angles_W`, `angles_X`, `angles_Y`, `angles_Z`)
VALUES (4500245, 0.4, 4501051, 600, 1, 1, 1, 2, -1, 0, 0, 0, 0, 0, 0, 1, 0, 0, 0/* Searing Tusker */)
     , (4500245, 0.7, 4501056, 600, 1, 1, 1, 2, -1, 0, 0, 0, 0, 0, 0, 1, 0, 0, 0/* Searing Rampager */)
     , (4500245, 0.82, 4501057, 600, 1, 1, 1, 2, -1, 0, 0, 0, 0, 0, 0, 1, 0, 0, 0/* Searing Chittick */)
     , (4500245, 0.91, 4501058, 600, 1, 1, 1, 2, -1, 0, 0, 0, 0, 0, 0, 1, 0, 0, 0/* Searing Reaper */)
     , (4500245, 1.0, 4501059, 600, 1, 1, 1, 2, -1, 0, 0, 0, 0, 0, 0, 1, 0, 0, 0/* Searing Sycophant */);
