-- Luminarch: a letter of Maelis Thorne. See Luminarch/WEEKLY-DUNGEONS.md. Made by creature-tools/weekly.py
DELETE FROM `weenie` WHERE `class_Id` = 4500486;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500486, 'lum4500486-letter4500486', 8, '2027-01-02 00:00:00') /* Book */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500486, 1, 8192)
     , (4500486, 5, 5)
     , (4500486, 8, 5)
     , (4500486, 9, 0)
     , (4500486, 16, 8)
     , (4500486, 19, 0)
     , (4500486, 33, 0)
     , (4500486, 93, 1044);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500486, 22, True)
     , (4500486, 69, True);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500486, 1, 'Maelis''s Letter')
     , (4500486, 16, 'The ink is still wet in places.');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500486, 1, 33554773)
     , (4500486, 3, 536870932)
     , (4500486, 8, 100667503)
     , (4500486, 22, 872415275);

INSERT INTO `weenie_properties_book` (`object_Id`, `max_Num_Pages`, `max_Num_Chars_Per_Page`)
VALUES (4500486, 5, 1000);

INSERT INTO `weenie_properties_book_page_data` (`object_Id`, `page_Id`, `author_Id`, `author_Name`, `author_Account`, `ignore_Author`, `page_Text`)
VALUES (4500486, 0, 4294967295, 'Maelis Thorne', 'prewritten', True, 'Traveler,

I opened the book at the page for Dungeon Manor, only to check a number. My thumb came away black.

The ink was wet. My grandfather drew that page before I was born.

I closed it, made tea, and opened it again. Still wet.')
     , (4500486, 1, 4294967295, 'Maelis Thorne', 'prewritten', True, 'DUNGEON MANOR
1.9S 19.8E

A drudge has moved into the great hall and put on a curtain. He receives visitors on a chair. The other drudges bow, and the ones who forget to are sent to bed without supper.

It would be funny if they weren''t so well drilled.')
     , (4500486, 2, 4294967295, 'Maelis Thorne', 'prewritten', True, 'ROCKY CRYPT
50.9S 69.2E

They buried a king there, and then ran out of stone for the door. So they used what was at hand. Somebody has been putting him back together ever since, and a week ago they found the head.

Bring something blunt.')
     , (4500486, 3, 4294967295, 'Maelis Thorne', 'prewritten', True, 'TREACHEROUS TUNNELS
75.1S 90.3E

Two ways lead in, and both of them go down. She lets the water take you a little further than you meant to go, and then a little further still.

Go together, and count yourselves often.')
     , (4500486, 4, 4294967295, 'Maelis Thorne', 'prewritten', True, 'Visit one of them. When enough have fallen, their master comes to see who is making the noise.

If you should find a pen down there, leave it where it is.

- Maelis');
