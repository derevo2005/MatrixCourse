```mermaid
classDiagram
direction TB

class Program {
    +Main()$ void
}

class Form1 {
    -numSize : NumericUpDown
    -gridInput : DataGridView
    -gridResult : DataGridView
    -comboMethod : ComboBox
    -btnRandom : Button
    -btnCalculate : Button
    -btnClear : Button
    -btnSave : Button
    -lblTime : Label
    -lblOperations : Label
    -lblComplexity : Label
    +Form1()
    -SetupUI() void
    -CreateGrid(x: int, y: int) DataGridView
    -UpdateGridSize() void
    -BtnRandom_Click(sender: object, e: EventArgs) void
    -BtnCalculate_Click(sender: object, e: EventArgs) void
    -BtnClear_Click(sender: object, e: EventArgs) void
    -BtnSave_Click(sender: object, e: EventArgs) void
    -Form1_Resize(sender: object, e: EventArgs) void
}

class Matrix {
    +Data : double[,]
    +Size : int
    +Matrix(size: int)
    +FillRandom() void
    +SetElement(row: int, col: int, value: double) void
    +InverseGauss(operationCount: long) double[,]
    +InverseGauss() double[,]
    +InverseBlocks(operationCount: long) double[,]
    +InverseBlocks() double[,]
    -GetSubMatrix(matrix: double[,], startRow: int, startCol: int, size: int) double[,]
    -AddMatrices(A: double[,], B: double[,], size: int, ops: long) double[,]
    -SubtractMatrices(A: double[,], B: double[,], size: int, ops: long) double[,]
    -MultiplyMatrices(A: double[,], B: double[,], size: int, ops: long) double[,]
}

Program ..> Form1 : <<instantiates>>
Form1 "1" --> "1..*" Matrix : створює та використовує
```
