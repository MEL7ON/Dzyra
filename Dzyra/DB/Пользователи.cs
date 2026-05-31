namespace Dzyra.DB
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Пользователи
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ID { get; set; }

        [StringLength(50)]
        public string Фамилия { get; set; }

        [StringLength(50)]
        public string Имя { get; set; }

        [StringLength(50)]
        public string Отчество { get; set; }

        [StringLength(50)]
        public string Логин { get; set; }

        [StringLength(50)]
        public string Пароль { get; set; }

        public int? ID_Должности { get; set; }

        public virtual Должности Должности { get; set; }
    }
}
