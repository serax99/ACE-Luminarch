-- Luminarch: a letter of Maelis Thorne. See Luminarch/WEEKLY-DUNGEONS.md. Made by creature-tools/weekly.py
DELETE FROM `weenie` WHERE `class_Id` = 4500488;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500488, 'lum4500488-letter4500488', 8, '2027-01-02 00:00:00') /* Book */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500488, 1, 8192)
     , (4500488, 5, 5)
     , (4500488, 8, 5)
     , (4500488, 9, 0)
     , (4500488, 16, 8)
     , (4500488, 19, 0)
     , (4500488, 33, 0)
     , (4500488, 93, 1044);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500488, 22, True)
     , (4500488, 69, True);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500488, 1, 'Maelis''s Letter')
     , (4500488, 16, 'The ink is still wet in places.');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500488, 1, 33554773)
     , (4500488, 3, 536870932)
     , (4500488, 8, 100667503)
     , (4500488, 22, 872415275);

INSERT INTO `weenie_properties_book` (`object_Id`, `max_Num_Pages`, `max_Num_Chars_Per_Page`)
VALUES (4500488, 5, 1000);

INSERT INTO `weenie_properties_book_page_data` (`object_Id`, `page_Id`, `author_Id`, `author_Name`, `author_Account`, `ignore_Author`, `page_Text`)
VALUES (4500488, 0, 4294967295, 'Maelis Thorne', 'prewritten', True, 'Traveler,

This came back from the Underground Forest: a lantern. Brass, dented on one side, still warm. There are letters scratched into the bottom.

A. T.

I have put it in the window. I can''t say why. It is what we did when I was small and he was late.')
     , (4500488, 1, 4294967295, 'Maelis Thorne', 'prewritten', True, 'WINTHURA''S GARDEN
43.1S 24.7E

Winthura planted it, and nobody can say what. The tumeroks have taken up the work. They water the bare stone every morning, in a row, and the old one with the rake tells them that it is coming along nicely.

Tread on the paths.')
     , (4500488, 2, 4294967295, 'Maelis Thorne', 'prewritten', True, 'WEB MAZE
49.4S 65.2E

The drudges in there don''t get lost any more. There is a thread along the wall, at the height of a hand, and it takes you where you want to go. I am told that it is slightly sticky.

Do not follow the thread.')
     , (4500488, 3, 4294967295, 'Maelis Thorne', 'prewritten', True, 'UNDERGROUND FOREST
31.6N 20.8E

Trees, under the ground, in leaf. And a light that walks between them as if it had lost something. My people followed it for an hour, and all of them say that it slowed down when they fell behind.

It isn''t kind. It only needs someone to see by it.')
     , (4500488, 4, 4294967295, 'Maelis Thorne', 'prewritten', True, 'Please go to one of them. You know by now how it is done.

The lantern has been burning for three days. I haven''t given it any oil.

- Maelis');
