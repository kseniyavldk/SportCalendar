import React, { useState } from "react";

export default function ExerciseItem({ exercise, onStatusChange }) {
  const statusToNumber = {
    Planned: 0,
    Completed: 1,
    Missed: 2,
  };
  const statusMap = {
    0: "Planned",
    1: "Completed",
    2: "Missed",
  };

  const [status, setStatus] = useState(statusMap[exercise.status]);

  const handleStatusToggle = async () => {
    const nextStatus =
      status === "Planned"
        ? "Completed"
        : status === "Completed"
          ? "Missed"
          : "Planned";

    try {
      const res = await fetch(
        `https://localhost:7103/api/exercises/${exercise.id}/status`,
        {
          method: "PATCH",
          headers: { "Content-Type": "application/json" },
          body: JSON.stringify({ status: statusToNumber[nextStatus] }),
        },
      );

      if (!res.ok) throw new Error("Failed to update status");

      setStatus(nextStatus);
      onStatusChange();
    } catch (err) {
      console.error(err);
      alert("Error changing status");
    }
  };

  const handleDelete = async () => {
    if (!window.confirm("Are you sure you want to delete this exercise?"))
      return;

    try {
      const res = await fetch(
        `https://localhost:7103/api/exercises/${exercise.id}`,
        { method: "DELETE" },
      );

      if (!res.ok) throw new Error("Failed to delete exercise");

      onStatusChange();
    } catch (err) {
      console.error(err);
      alert("Error deleting exercise");
    }
  };

  return (
    <div
      style={{
        display: "flex",
        justifyContent: "space-between",
        margin: "5px 0",
      }}
    >
      <span>
        {exercise.activityTypeName}: {exercise.value} {exercise.unit} [{status}]
      </span>
      <div>
        <button onClick={handleStatusToggle} style={{ marginRight: "5px" }}>
          Change Status
        </button>
        <button
          onClick={handleDelete}
          style={{ backgroundColor: "red", color: "white" }}
        >
          Delete
        </button>
      </div>
    </div>
  );
}
