import React from "react";
import { DayPicker } from "react-day-picker";
import "react-day-picker/dist/style.css";
import "./Calendar.css";

export default function Calendar({ selectedDate, setSelectedDate }) {
  const today = new Date();

  const handleSelect = (date) => {
    if (!date) return;
    setSelectedDate(date);
  };

  return (
    <DayPicker
      mode="single"
      selected={selectedDate}
      onSelect={handleSelect}
      modifiers={{ today }}
      modifiersClassNames={{ today: "today" }}
    />
  );
}
