import React, { useEffect, useState } from "react";
import ExerciseItem from "./ExerciseItem";

export default function ExerciseList({ date, refresh }) {
  const [exercises, setExercises] = useState([]);

  const fetchExercises = async () => {
    try {
      if (!date) return;

      const currentDate = date instanceof Date ? date : new Date(date);

      const isoDate =
        currentDate.getFullYear() +
        "-" +
        String(currentDate.getMonth() + 1).padStart(2, "0") +
        "-" +
        String(currentDate.getDate()).padStart(2, "0");

      const res = await fetch(
        `https://localhost:7103/api/exercises/bydate?date=${isoDate}`,
      );

      if (!res.ok) {
        const text = await res.text();
        throw new Error(text);
      }

      const data = await res.json();
      setExercises(data);
    } catch (err) {
      console.error(err);
      setExercises([]);
    }
  };
  useEffect(() => {
    if (date) {
      fetchExercises();
    }
  }, [date, refresh]);

  const currentDate = date instanceof Date ? date : new Date(date);

  return (
    <div style={{ marginTop: "20px" }}>
      <h3>Exercises for {currentDate.toDateString()}</h3>
      {exercises.length === 0 ? (
        <p>No exercises yet.</p>
      ) : (
        exercises.map((e) => (
          <ExerciseItem
            key={e.id}
            exercise={e}
            onStatusChange={fetchExercises}
          />
        ))
      )}
    </div>
  );
}
