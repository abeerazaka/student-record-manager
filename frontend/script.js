const apiUrl = "http://localhost:5256/api/Students";

const form = document.getElementById("studentForm");

async function loadStudents() {

    const response = await fetch(apiUrl);

    const students = await response.json();

    const table = document.getElementById("studentTable");

    table.innerHTML = "";

    students.forEach(student => {

        table.innerHTML += `
            <tr>
                <td>${student.name}</td>
                <td>${student.department}</td>
                <td>${student.age}</td>

                <td>
                    <button onclick="editStudent('${student.id}', '${student.name}', '${student.department}', ${student.age})">
                        Edit
                    </button>

                    <button onclick="deleteStudent('${student.id}')">
                        Delete
                    </button>
                </td>
            </tr>
        `;
    });
}

form.addEventListener("submit", async (e) => {

    e.preventDefault();

    const id = document.getElementById("studentId").value;

    const student = {
        id: id || null,
        name: document.getElementById("name").value,
        department: document.getElementById("department").value,
        age: parseInt(document.getElementById("age").value)
    };

    if (student.name === "" || student.department === "") {
        alert("Please fill all fields");
        return;
    }

    if (id) {

        await fetch(`${apiUrl}/${id}`, {
            method: "PUT",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify(student)
        });

    } else {

        await fetch(apiUrl, {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify(student)
        });
    }

    form.reset();

    loadStudents();
});

function editStudent(id, name, department, age) {

    document.getElementById("studentId").value = id;
    document.getElementById("name").value = name;
    document.getElementById("department").value = department;
    document.getElementById("age").value = age;
}

async function deleteStudent(id) {

    await fetch(`${apiUrl}/${id}`, {
        method: "DELETE"
    });

    loadStudents();
}

loadStudents();