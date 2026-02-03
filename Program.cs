using System;

// 1에서 100 사이의 임의의 숫자 생성
Random random = new Random();
int targetNumber = random.Next(1, 101);
int attempts = 0;
bool isCorrect = false;

Console.WriteLine("숫자 맞추기 게임 (Up/Down)을 시작합니다!");
Console.WriteLine("1부터 100 사이의 숫자를 맞춰보세요.");

// 게임 루프: 정답을 맞출 때까지 반복
while (!isCorrect)
{
    Console.Write("추측한 숫자를 입력하세요: ");
    string? input = Console.ReadLine();

    // 입력 스트림이 끝난 경우 종료
    if (input == null) break;

    // 입력 유효성 검사: 숫자가 아닌 값이 입력된 경우 예외 처리
    if (!int.TryParse(input, out int guess))
    {
        Console.WriteLine("오류: 유효한 숫자를 입력해 주세요.");
        continue;
    }

    attempts++;

    // 비교 로직
    if (guess < targetNumber)
    {
        // 입력값이 목표값보다 작은 경우
        Console.WriteLine("Up!");
    }
    else if (guess > targetNumber)
    {
        // 입력값이 목표값보다 큰 경우
        Console.WriteLine("Down!");
    }
    else
    {
        // 정답을 맞춘 경우
        isCorrect = true;
        Console.WriteLine("Correct!");
        Console.WriteLine($"축하합니다! 총 {attempts}번의 시도 끝에 정답을 맞추셨습니다.");
    }
}
