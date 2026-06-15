using GymManagementSystem.BLL.IServices;
using GymManagementSystem.BLL.ViewModels.MemberViewModels;
using GymManagementSystem.DAL.Repositories.IRepo;
using GymManagmentSystem.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.BLL.Services
{
   public class MemberService :IMemberService
   {
        private readonly IGenericRepo<Member> _memberRepository;
        private readonly IGenericRepo<MemberShip> _membershipRepository;
        private readonly IGenericRepo<Plan> _planRepository;
        private readonly IGenericRepo<HealthRecord> _healthRecordRepository;
        private readonly IGenericRepo<Booking> _bookingRepository;

        public MemberService(IGenericRepo<Member> MemberRepository, IGenericRepo<MemberShip> membershipRepository,
            IGenericRepo<Plan> planRepository, IGenericRepo<HealthRecord> HealthRecordRepository,
            IGenericRepo<Booking> bookingRepository)
        {
            _memberRepository = MemberRepository;
            _membershipRepository = membershipRepository;
            _planRepository = planRepository;
            _healthRecordRepository = HealthRecordRepository;
            _bookingRepository = bookingRepository;
        }

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel model)
        {
           
            var emailExist = await _memberRepository.AnyAsync(x => x.Email == model.Email);
            
            var phoneExist = await _memberRepository.AnyAsync(x => x.Phone == model.Phone);
            if (emailExist || phoneExist)
            {
                return false;
            }
           
            var member = new Member()
            {
                Name = model.Name,
                Email = model.Email,
                Phone = model.Phone,
                DateOfBirth = model.DateOfBirth,
                Gender = model.Gender,
                Address = new Address
                {
                    BuildingNumber = model.BuildingNumber,
                    City = model.City,
                    street = model.Street
                },
                HealthRecord = new HealthRecord()
                {
                    BloodType = model.HealthRecordViewModel.BloodType,
                    Height = model.HealthRecordViewModel.Height,
                    Weight = model.HealthRecordViewModel.Weight,


                }

            };
            var result = await _memberRepository.AddAsync(member);
            return result > 0;
        }




        public async Task<IEnumerable<MemberViewModel>> GetALLMembersAsync()
        {
            var members = await _memberRepository.GetAllAsync();
            if (!members.Any())
            {
                return [];
            }
            var MemberViewModels = members.Select(m => new MemberViewModel
            {
                Id = m.Id,
                Name = m.Name,
                Email = m.Email,
                Phone = m.Phone,
                Photo = m.Photo,
                Gender = m.Gender.ToString(),

            });
            return MemberViewModels;

        }

        public async Task<MemberViewModel?> GetMemberDetailsAsync(int memberId)
        {
            var Member = await _memberRepository.GetByIdAsync(memberId);
            if (Member is null)
            {
                return null;
            }
            var ViewModel = new MemberViewModel
            {

                Name = Member.Name,
                Email = Member.Email,
                Phone = Member.Phone,
                DateOfBirth = Member.DateOfBirth.ToShortDateString(),
                Gender = Member.Gender.ToString(),
                Address = $"{Member.Address.BuildingNumber}-{Member.Address.street}-{Member.Address.City}",


            };
            var ActiveMembership = await _membershipRepository.FirstOrDefaultAsync(m => m.MemberId == memberId && m.EndDate > DateTime.Now);
            if (ActiveMembership is not null)
            {
                var ActivePlan = await _planRepository.GetByIdAsync(ActiveMembership.PlanId);
                ViewModel.PlanName = ActivePlan?.Name;
                ViewModel.MembershipStartDate = ActiveMembership.CreatedAt.ToShortDateString();
                ViewModel.MembershipEndDate = ActiveMembership.EndDate.ToShortDateString();
            }
            return ViewModel;
        }

        public async Task<HealthRecordViewModel?> GetmemberHealthRecordAsync(int memberId)
        {
            var Record = await _healthRecordRepository.FirstOrDefaultAsync(x => x.MemberId == memberId);
            if (Record is null) return null;
            else
            {
                return new HealthRecordViewModel()
                {

                    Weight = Record.Weight,
                    BloodType = Record.BloodType,
                    Height = Record.Height,
                    Note = Record.Note
                };

            }
        }

        public async Task<MemberToUpdateViewModel?> GetMemberToUpdateAsync(int memberid)
        {
            var Member = await _memberRepository.GetByIdAsync(memberid);
            if (Member is null)
            {
                return null;
            }
            else
            {
                return new MemberToUpdateViewModel()
                {
                    Name = Member.Name,
                    Email = Member.Email,
                    Phone = Member.Phone,
                    Street = Member.Address.street,
                    City = Member.Address.City,
                    BuildingNumber = Member.Address.BuildingNumber,
                    Photo = Member.Photo,


                };

            }
        }

        public async Task<bool> RemoveMemberAsync(int id)
        {
            var Member = await _memberRepository.GetByIdAsync(id);
            if (Member is null) return false;
            var HasFutureSessions = await _bookingRepository.AnyAsync(b => b.MemberId == id && b.Session.StartDate > DateTime.Now);
            if (HasFutureSessions) return false;
            var result = await _memberRepository.DeleteAsync(Member);
            return result > 0;
        }

        public async Task<bool> UpdateMemberDetailsAsync(int id, MemberToUpdateViewModel model)
        {
            var Member = await _memberRepository.GetByIdAsync(id);
            if (Member is null) return false;

            if (await _memberRepository.AnyAsync(M => M.Email == model.Email && M.Id != id))
            {
                return false;
            }
            if (await _memberRepository.AnyAsync(M => M.Phone == model.Phone && M.Id != id))
            {
                return false;
            }
            Member.Email = model.Email;
            Member.Phone = model.Phone;
            Member.Address.City = model.City;
            Member.Address.BuildingNumber = model.BuildingNumber;
            Member.Address.street = model.Street;
            Member.UpdatedAt = DateTime.Now;

            var result = await _memberRepository.UpdateAsync(Member);
            return result > 0 ? true : false;


        }
    }
}
