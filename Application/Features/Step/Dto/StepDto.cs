﻿using Application.Features.SubSteps.Dto;

namespace Application.Features.Steps.Dto
{
    public class StepDto
    {
        public long Id { get; set; }
        public int Order { get; set; }
        public string StepName { get; set; }
        public string Description { get; set; }
        public bool IsCompleted { get; set; }
        public List<SubStepDto> SubSteps { get; set; }
    }
}
