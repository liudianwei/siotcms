using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace CMS.Unit.Trend.Utils;

public static class TaskPool
{
	public static void RunDisOrder<TSource>(IEnumerable<TSource> source, Func<TSource, Task> action, int parallelCount = 5)
	{
		if (!source.Any())
		{
			return;
		}
		CancellationTokenSource cancel = new CancellationTokenSource();
		List<Task> list = new List<Task>();
		List<Exception> errors = new List<Exception>();
		try
		{
			foreach (TSource item in source)
			{
				list.Add(Task.Run(async () =>
				{
					try
					{
						await action(item);
					}
					catch (Exception item2)
					{
						cancel.Cancel();
						errors.Add(item2);
					}
				}, cancel.Token));
				if (list.Count == parallelCount)
				{
					Task.WaitAny(list.ToArray());
					list = list.Where((Task e) => e.Status != TaskStatus.RanToCompletion).ToList();
				}
			}
			Task.WaitAll(list.ToArray());
		}
		catch (AggregateException ex)
		{
			if (errors.Any())
			{
				throw new AggregateException(errors);
			}
			throw ex;
		}
	}

	public static void RunOrder<TSource>(IEnumerable<TSource> source, Func<TSource, Task> action, Func<bool>? breakFunc = null, int parallelCount = 5)
	{
		if (!source.Any())
		{
			return;
		}
		CancellationTokenSource cancel = new CancellationTokenSource();
		List<Task> list = new List<Task>();
		List<Exception> errors = new List<Exception>();
		foreach (TSource item in source)
		{
			list.Add(Task.Run(async () =>
			{
				try
				{
					await action(item);
				}
				catch (Exception item2)
				{
					cancel.Cancel();
					errors.Add(item2);
				}
			}, cancel.Token));
			if (list.Count == parallelCount)
			{
				Task.WaitAll(list.ToArray());
				list.Clear();
				if (breakFunc != null && breakFunc())
				{
					break;
				}
			}
		}
		Task.WaitAll(list.ToArray());
		if (!errors.Any())
		{
			return;
		}
		throw new AggregateException(errors);
	}
}
