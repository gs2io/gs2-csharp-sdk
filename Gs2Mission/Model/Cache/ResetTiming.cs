/*
 * Copyright 2016 Game Server Services, Inc. or its affiliates. All Rights
 * Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License").
 * You may not use this file except in compliance with the License.
 * A copy of the License is located at
 *
 *  http://www.apache.org/licenses/LICENSE-2.0
 *
 * or in the "license" file accompanying this file. This file is distributed
 * on an "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either
 * express or implied. See the License for the specific language governing
 * permissions and limitations under the License.
 * deny overwrite
 */

using System;
using Gs2.Core.Util;

namespace Gs2.Gs2Mission.Model.Cache
{
    // GS2-Mission のサーバーと同じ決まりで、now より後の最初のリセット時刻（UNIX 時間・ミリ秒）を求める。
    // 時刻はすべて UTC。設定が足りない・知らない種類なら null（呼び出し側はサーバーに問い合わせる）
    internal static class ResetTiming
    {
        private const long NotReset = 4102412400000L;
        private const long MillisOfDay = 24L * 60 * 60 * 1000;

        internal static long Now(int? timeOffset) => UnixTime.ToUnixTime(DateTime.UtcNow) + (timeOffset ?? 0) * 1000L;

        internal static long? Next(
            long now,
            string resetType,
            int? resetDayOfMonth,
            string resetDayOfWeek,
            int? resetHour,
            long? anchorTimestamp,
            int? days
        ) {
            if (resetType == "notReset") {
                return NotReset;
            }
            if (resetType == "days") {
                if (anchorTimestamp == null || days == null || days <= 0) {
                    return null;
                }
                var period = days.Value * MillisOfDay;
                var elapsed = (now - anchorTimestamp.Value) % period;
                return now - (elapsed < 0 ? elapsed + period : elapsed) + period;
            }
            if (resetHour == null || resetHour < 0 || resetHour > 23) {
                return null;
            }
            var current = DateTimeOffset.FromUnixTimeMilliseconds(now);
            var today = new DateTimeOffset(current.Year, current.Month, current.Day, resetHour.Value, 0, 0, TimeSpan.Zero);
            switch (resetType) {
                case "daily":
                    return (today > current ? today : today.AddDays(1)).ToUnixTimeMilliseconds();
                case "weekly": {
                    if (!Enum.TryParse<DayOfWeek>(resetDayOfWeek, true, out var dayOfWeek) || !Enum.IsDefined(typeof(DayOfWeek), dayOfWeek)) {
                        return null;
                    }
                    var next = today.AddDays(((int)dayOfWeek - (int)today.DayOfWeek + 7) % 7);
                    return (next > current ? next : next.AddDays(7)).ToUnixTimeMilliseconds();
                }
                case "monthly": {
                    if (resetDayOfMonth == null || resetDayOfMonth < 1 || resetDayOfMonth > 31) {
                        return null;
                    }
                    var firstDay = today.AddDays(1 - today.Day);
                    var next = InMonth(firstDay, resetDayOfMonth.Value);
                    return (next > current ? next : InMonth(firstDay.AddMonths(1), resetDayOfMonth.Value)).ToUnixTimeMilliseconds();
                }
                default:
                    return null;
            }
        }

        // その月に無い日なら月末
        private static DateTimeOffset InMonth(DateTimeOffset firstDay, int day) =>
            firstDay.AddDays(Math.Min(day, DateTime.DaysInMonth(firstDay.Year, firstDay.Month)) - 1);
    }
}
