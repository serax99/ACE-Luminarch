-- Luminarch: a letter of Maelis Thorne. See Luminarch/WEEKLY-DUNGEONS.md. Made by creature-tools/weekly.py
DELETE FROM `weenie` WHERE `class_Id` = 4500490;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500490, 'lum4500490-letter4500490', 8, '2027-01-02 00:00:00') /* Book */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500490, 1, 8192)
     , (4500490, 5, 5)
     , (4500490, 8, 5)
     , (4500490, 9, 0)
     , (4500490, 16, 8)
     , (4500490, 19, 0)
     , (4500490, 33, 0)
     , (4500490, 93, 1044);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500490, 22, True)
     , (4500490, 69, True);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500490, 1, 'Maelis''s Letter')
     , (4500490, 16, 'The ink is still wet in places.');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500490, 1, 33554773)
     , (4500490, 3, 536870932)
     , (4500490, 8, 100667503)
     , (4500490, 22, 872415275);

INSERT INTO `weenie_properties_book` (`object_Id`, `max_Num_Pages`, `max_Num_Chars_Per_Page`)
VALUES (4500490, 5, 1000);

INSERT INTO `weenie_properties_book_page_data` (`object_Id`, `page_Id`, `author_Id`, `author_Name`, `author_Account`, `ignore_Author`, `page_Text`)
VALUES (4500490, 0, 4294967295, 'Maelis Thorne', 'prewritten', True, 'Traveler,

Everybody asks me who is waking these places. I think I have known since the chalk.

A map is a way of remembering. He never came out, and he never quite died. He sits down there in the dark and goes through his book by heart, page after page, so as not to lose it. And each place that he remembers wakes up, because somebody has finally thought of it.')
     , (4500490, 1, 4294967295, 'Maelis Thorne', 'prewritten', True, 'DUNGEON MUDDY
27.0S 71.0E

The first page my grandfather ever drew, when he was nine. It shows a round man made of mud, with the words: he lives here. Nobody did, of course.

Somebody does now. He is very much like the drawing.')
     , (4500490, 2, 4294967295, 'Maelis Thorne', 'prewritten', True, 'DUNGEON OF CORPSES
56.1S 49.7W

He carried the other end of the measuring line, for thirty years. We buried him in the village, and I was there. He is pacing out the halls again and calling numbers into the dark, and something answers with the next one.

Be gentle, if he lets you.')
     , (4500490, 3, 4294967295, 'Maelis Thorne', 'prewritten', True, 'DUNGEON BINAR
6.2S 20.0E

The last page. It was never finished. He went in with a lantern to draw the end of it, and the page stops in the middle of a line.

You will find my grandfather there. Only the strongest can stand in front of him, and I don''t think that he will know you.')
     , (4500490, 4, 4294967295, 'Maelis Thorne', 'prewritten', True, 'He won''t stop if you ask. But beat him, and he sleeps for a while, and everything sleeps with him.

Then he will begin again at the first page. He could never leave a page alone. When he does, I will write to you.

The lantern stays in the window.

- Maelis');
