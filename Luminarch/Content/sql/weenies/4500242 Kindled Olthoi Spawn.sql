-- Luminarch: a random spawn of tier 2: Kindled Olthoi, or one of the four others of its kind and tier. Made by creature-tools/overworld.py
DELETE FROM `weenie` WHERE `class_Id` = 4500242;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500242, 'lum4500242-kindledolthoispawn', 1, '2026-12-30 00:00:00') /* Generic */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500242, 81, 1)
     , (4500242, 82, 1)
     , (4500242, 93, 1044);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500242, 1, True)
     , (4500242, 11, True)
     , (4500242, 18, True);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500242, 41, 600)
     , (4500242, 43, 5);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500242, 1, 'Kindled Olthoi Spawn');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500242, 1, 33555051)
     , (4500242, 8, 100667494);

INSERT INTO `weenie_properties_generator` (`object_Id`, `probability`, `weenie_Class_Id`, `delay`, `init_Create`, `max_Create`, `when_Create`, `where_Create`, `stack_Size`, `palette_Id`, `shade`, `obj_Cell_Id`, `origin_X`, `origin_Y`, `origin_Z`, `angles_W`, `angles_X`, `angles_Y`, `angles_Z`)
VALUES (4500242, 0.5, 4501024, 600, 1, 1, 1, 2, -1, 0, 0, 0, 0, 0, 0, 1, 0, 0, 0/* Kindled Olthoi */)
     , (4500242, 0.8, 4501026, 600, 1, 1, 1, 2, -1, 0, 0, 0, 0, 0, 0, 1, 0, 0, 0/* Kindled Olthoi Worker */)
     , (4500242, 0.86, 4501027, 600, 1, 1, 1, 2, -1, 0, 0, 0, 0, 0, 0, 1, 0, 0, 0/* Kindled Carenzi */)
     , (4500242, 0.92, 4501028, 600, 1, 1, 1, 2, -1, 0, 0, 0, 0, 0, 0, 1, 0, 0, 0/* Kindled Mercenary */)
     , (4500242, 1.0, 4501029, 600, 1, 1, 1, 2, -1, 0, 0, 0, 0, 0, 0, 1, 0, 0, 0/* Kindled Hea Shaman */);
