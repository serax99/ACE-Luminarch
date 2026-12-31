-- Luminarch: a random spawn of tier 3: Gleaming Tusker, or one of the four others of its kind and tier. Made by creature-tools/overworld.py
DELETE FROM `weenie` WHERE `class_Id` = 4500243;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500243, 'lum4500243-gleamingtuskerspawn', 1, '2026-12-30 00:00:00') /* Generic */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500243, 81, 1)
     , (4500243, 82, 1)
     , (4500243, 93, 1044);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500243, 1, True)
     , (4500243, 11, True)
     , (4500243, 18, True);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500243, 41, 600)
     , (4500243, 43, 5);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500243, 1, 'Gleaming Tusker Spawn');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500243, 1, 33555051)
     , (4500243, 8, 100667494);

INSERT INTO `weenie_properties_generator` (`object_Id`, `probability`, `weenie_Class_Id`, `delay`, `init_Create`, `max_Create`, `when_Create`, `where_Create`, `stack_Size`, `palette_Id`, `shade`, `obj_Cell_Id`, `origin_X`, `origin_Y`, `origin_Z`, `angles_W`, `angles_X`, `angles_Y`, `angles_Z`)
VALUES (4500243, 0.4, 4501034, 600, 1, 1, 1, 2, -1, 0, 0, 0, 0, 0, 0, 1, 0, 0, 0/* Gleaming Tusker */)
     , (4500243, 0.7, 4501036, 600, 1, 1, 1, 2, -1, 0, 0, 0, 0, 0, 0, 1, 0, 0, 0/* Gleaming Goldenback */)
     , (4500243, 0.82, 4501037, 600, 1, 1, 1, 2, -1, 0, 0, 0, 0, 0, 0, 1, 0, 0, 0/* Gleaming Chittick */)
     , (4500243, 0.91, 4501038, 600, 1, 1, 1, 2, -1, 0, 0, 0, 0, 0, 0, 1, 0, 0, 0/* Gleaming Reaper */)
     , (4500243, 1.0, 4501039, 600, 1, 1, 1, 2, -1, 0, 0, 0, 0, 0, 0, 1, 0, 0, 0/* Gleaming Sycophant */);
