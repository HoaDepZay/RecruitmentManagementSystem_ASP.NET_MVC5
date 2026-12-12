window.nexusInterviewCalendar = function (config) {
    const today = new Date();
    const initialDate = config.initialDate || `${today.getFullYear()}-${String(today.getMonth() + 1).padStart(2, '0')}-${String(today.getDate()).padStart(2, '0')}`;
    const initialParts = initialDate.split('-').map(Number);

    return {
        events: config.events || [],
        year: initialParts[0],
        month: initialParts[1] - 1,
        selectedDate: initialDate,
        weekdays: ['T2', 'T3', 'T4', 'T5', 'T6', 'T7', 'CN'],

        get monthLabel() {
            const label = new Intl.DateTimeFormat('vi-VN', { month: 'long', year: 'numeric' }).format(new Date(this.year, this.month, 1));
            return label.charAt(0).toLocaleUpperCase('vi-VN') + label.slice(1);
        },

        get calendarDays() {
            const firstDay = new Date(this.year, this.month, 1);
            const mondayOffset = (firstDay.getDay() + 6) % 7;
            const gridStart = new Date(this.year, this.month, 1 - mondayOffset);

            return Array.from({ length: 42 }, (_, index) => {
                const date = new Date(gridStart.getFullYear(), gridStart.getMonth(), gridStart.getDate() + index);
                const key = this.toDateKey(date);
                const events = this.eventsOn(key);
                return {
                    key,
                    number: date.getDate(),
                    isCurrentMonth: date.getMonth() === this.month,
                    isSelected: key === this.selectedDate,
                    isToday: key === this.toDateKey(new Date()),
                    accessibleLabel: `${date.getDate()} ${this.monthLabel}${events.length ? `, ${events.length} lịch phỏng vấn` : ''}`,
                    events
                };
            });
        },

        get selectedDateLabel() {
            return new Intl.DateTimeFormat('vi-VN', {
                weekday: 'long', day: 'numeric', month: 'long', year: 'numeric'
            }).format(new Date(`${this.selectedDate}T00:00:00`));
        },

        get selectedEvents() {
            return this.eventsOn(this.selectedDate);
        },

        get monthEventCount() {
            return this.events.filter(event => {
                const date = new Date(event.startsAt);
                return date.getFullYear() === this.year && date.getMonth() === this.month;
            }).length;
        },

        toDateKey(date) {
            return `${date.getFullYear()}-${String(date.getMonth() + 1).padStart(2, '0')}-${String(date.getDate()).padStart(2, '0')}`;
        },

        eventsOn(dateKey) {
            return this.events
                .filter(event => this.toDateKey(new Date(event.startsAt)) === dateKey)
                .sort((left, right) => new Date(left.startsAt) - new Date(right.startsAt));
        },

        selectDay(dateKey) {
            this.selectedDate = dateKey;
        },

        previousMonth() {
            const date = new Date(this.year, this.month - 1, 1);
            this.year = date.getFullYear();
            this.month = date.getMonth();
            this.selectedDate = this.toDateKey(date);
        },

        nextMonth() {
            const date = new Date(this.year, this.month + 1, 1);
            this.year = date.getFullYear();
            this.month = date.getMonth();
            this.selectedDate = this.toDateKey(date);
        },

        goToToday() {
            const date = new Date();
            this.year = date.getFullYear();
            this.month = date.getMonth();
            this.selectedDate = this.toDateKey(date);
        },

        formatTime(value) {
            return new Intl.DateTimeFormat('vi-VN', { hour: '2-digit', minute: '2-digit' }).format(new Date(value));
        }
    };
};
