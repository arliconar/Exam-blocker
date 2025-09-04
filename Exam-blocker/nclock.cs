using System;

namespace Exam_blocker
{
	public class nclock
	{

		public int min = 0;
		public int hor = 0;
		public int seg = 0;
		public DateTime endate;
		public nclock()
		{
			seg = 0;
			min = 0;
			hor = 0;
			endate = DateTime.Now;

		}
		private void calculate()
		{
			if (seg == 60)
			{
				min++;
				seg = 0;
			}

			if (min == 60)
			{
				hor++;
				min = 0;
			}

			if (hor == 24)
				hor = 0;

			if (seg < 0)
			{
				seg = 59;
				min--;
			}
			if (min < 0)
			{
				min = 59;
				hor--;
			}
			if (hor < 0)
				hor = 24;
		}


		public void tickup()
		{
			seg++;
			calculate();
		}
		public void tickdown()
		{
			seg--;
			calculate();
		}
		public void restart()
		{
			seg = 0; min=0; hor=0;
		}
		public override string ToString()
		{
			return string.Format("{0:00}:{1:00}:{2:00}", hor, min, seg);
		}
	}
}
