-- Luminarch: a random spawn of tier 10: Resplendent Olthoi seven times of ten, else another creature of the tier. Made by creature-tools/overworld.py
DELETE FROM `weenie` WHERE `class_Id` = 4500250;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500250, 'lum4500250-resplendentolthoispawn', 1, '2026-12-30 00:00:00') /* Generic */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500250, 81, 1)
     , (4500250, 82, 1)
     , (4500250, 93, 1044);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500250, 1, True)
     , (4500250, 11, True)
     , (4500250, 18, True);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500250, 41, 600)
     , (4500250, 43, 5);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500250, 1, 'Resplendent Olthoi Spawn');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500250, 1, 33555051)
     , (4500250, 8, 100667494);

INSERT INTO `weenie_properties_generator` (`object_Id`, `probability`, `weenie_Class_Id`, `delay`, `init_Create`, `max_Create`, `when_Create`, `where_Create`, `stack_Size`, `palette_Id`, `shade`, `obj_Cell_Id`, `origin_X`, `origin_Y`, `origin_Z`, `angles_W`, `angles_X`, `angles_Y`, `angles_Z`)
VALUES (4500250, 0.7, 4501104, 600, 1, 1, 1, 2, -1, 0, 0, 0, 0, 0, 0, 1, 0, 0, 0/* Resplendent Olthoi */)
     , (4500250, 0.8, 4501101, 600, 1, 1, 1, 2, -1, 0, 0, 0, 0, 0, 0, 1, 0, 0, 0/* Resplendent Skeleton */)
     , (4500250, 0.9, 4501102, 600, 1, 1, 1, 2, -1, 0, 0, 0, 0, 0, 0, 1, 0, 0, 0/* Resplendent Banderling */)
     , (4500250, 1, 4501103, 600, 1, 1, 1, 2, -1, 0, 0, 0, 0, 0, 0, 1, 0, 0, 0/* Resplendent Virindi */);
