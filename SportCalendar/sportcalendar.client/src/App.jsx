import React, { useEffect, useState } from "react";
import Calendar from "./components/Calendar";
import ExerciseList from "./components/ExerciseList";
import AddExerciseForm from "./components/AddExerciseForm";

function App() {
  const [selectedDate, setSelectedDate] = useState(new Date());
  const [refresh, setRefresh] = useState(false);
  const [activityTypes, setActivityTypes] = useState([]);

  useEffect(() => {
    const fetchTypes = async () => {
      try {
        const res = await fetch("https://localhost:7103/api/activity-types");
        if (!res.ok) throw new Error("Failed to load activity types");
        const data = await res.json();
        setActivityTypes(data);
      } catch (err) {
        console.error(err);
      }
    };

    fetchTypes();
  }, []);

  return (
    <div style={{ padding: "20px" }}>
      <h1>Sport Calendar</h1>
      <Calendar selectedDate={selectedDate} setSelectedDate={setSelectedDate} />
      {activityTypes.length > 0 && (
        <AddExerciseForm
          date={selectedDate}
          activityTypes={activityTypes}
          onAdded={() => setRefresh(!refresh)}
        />
      )}
      <ExerciseList date={selectedDate} refresh={refresh} />{" "}
    </div>
  );
}

export default App;
